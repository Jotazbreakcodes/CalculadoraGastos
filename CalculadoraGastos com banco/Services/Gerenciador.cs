using CalculadoraGastos.Models;
using MySqlConnector;

namespace CalculadoraGastos.Services
{
    public class Gerenciador
    {
        private readonly string _connectionString;

        public Gerenciador(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ControleFinanceiro")
                ?? throw new InvalidOperationException("A conexão ControleFinanceiro não foi configurada.");
        }

        private MySqlConnection CriarConexao()
        {
            return new MySqlConnection(_connectionString);
        }

        public void Add(Despesa despesa)
        {
            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = @"
                INSERT INTO despesas (descricao, valor, tipo, categoria)
                VALUES (@descricao, @valor, @tipo, @categoria);
                SELECT LAST_INSERT_ID();";

            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@descricao", despesa.Descricao);
            comando.Parameters.AddWithValue("@valor", despesa.Valor);
            comando.Parameters.AddWithValue("@tipo", (int)despesa.Tipo);
            comando.Parameters.AddWithValue("@categoria", despesa.Categoria);

            despesa.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        public List<Despesa> ObterTodas()
        {
            var despesas = new List<Despesa>();

            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = @"
                SELECT id, descricao, valor, tipo, categoria
                FROM despesas
                ORDER BY id;";

            using var comando = new MySqlCommand(sql, conexao);
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                despesas.Add(new Despesa(
                    leitor.GetInt32("id"),
                    leitor.GetString("descricao"),
                    leitor.GetDecimal("valor"),
                    (Tipotrans)leitor.GetInt32("tipo"),
                    leitor.GetString("categoria")
                ));
            }

            return despesas;
        }

        public bool Remover(int id)
        {
            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = "DELETE FROM despesas WHERE id = @id;";
            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@id", id);

            return comando.ExecuteNonQuery() > 0;
        }

        public decimal Entradas()
        {
            return SomarPorTipo(Tipotrans.Entrou);
        }

        public decimal Saidas()
        {
            return SomarPorTipo(Tipotrans.Saiu);
        }

        private decimal SomarPorTipo(Tipotrans tipo)
        {
            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = "SELECT COALESCE(SUM(valor), 0) FROM despesas WHERE tipo = @tipo;";
            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@tipo", (int)tipo);

            return Convert.ToDecimal(comando.ExecuteScalar());
        }

        public decimal ObterSaldo()
        {
            return Entradas() - Saidas();
        }

        public Dictionary<string, decimal> GastosPorCategoria()
        {
            var resultado = new Dictionary<string, decimal>();

            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = @"
                SELECT categoria, SUM(valor) AS total
                FROM despesas
                WHERE tipo = @tipo
                GROUP BY categoria
                ORDER BY categoria;";

            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@tipo", (int)Tipotrans.Saiu);
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                resultado[leitor.GetString("categoria")] = leitor.GetDecimal("total");
            }

            return resultado;
        }

        public string Diagnosticar()
        {
            var saldo = ObterSaldo();

            if (saldo < 0)
                return "Saldo negativo. Veja esse artigo de como manter sua vida financeira mais organizada";

            if (saldo == 0)
                return "Saldo zerado. Veja aqui dicas de como economizar um pouco mais no final do mês";

            return $"Você economizou R${saldo:N2} esse mês. Veja aqui dicas de como investir seu dinheiro";
        }

        public void Limpar()
        {
            using var conexao = CriarConexao();
            conexao.Open();

            const string sql = "DELETE FROM despesas;";
            using var comando = new MySqlCommand(sql, conexao);
            comando.ExecuteNonQuery();
        }
    }
}
