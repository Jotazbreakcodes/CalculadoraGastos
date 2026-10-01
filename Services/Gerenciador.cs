using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalculadoraGastos.Models;

namespace CalculadoraGastos.Services
{
   
        public class Gerenciador
        {
            private readonly List<Despesa> despesas = new();

            public void Add(Despesa despesa)
            {
                despesas.Add(despesa);
            }

            public List<Despesa> ObterTodas()
            {
                return despesas
                    .OrderBy(d => d.Id)
                    .ToList();
            }

            public bool Remover(int id)
            {
                var despesa = despesas.FirstOrDefault(d => d.Id == id);

                if (despesa == null)
                {
                    return false;
                }

                despesas.Remove(despesa);
                return true;
            }

            public decimal Entradas()
            {
                return despesas
                    .Where(d => d.Tipo == Tipotrans.Entrou)
                    .Sum(d => d.Valor);
            }

            public decimal Saidas()
            {
                return despesas
                    .Where(d => d.Tipo == Tipotrans.Saiu)
                    .Sum(d => d.Valor);
            }

            public decimal ObterSaldo()
            {
                return Entradas() - Saidas();
            }

            public Dictionary<string, decimal> GastosPorCategoria()
            {
                return despesas
                    .Where(d => d.Tipo == Tipotrans.Saiu)
                    .GroupBy(d => d.Categoria)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(d => d.Valor)
                    );
            }

            public string Diagnosticar()
            {
                var saldo = ObterSaldo();

                if (saldo < 0)
                {
                    return "Saldo negativo. Veja esse artigo de como manter sua vida financeira mais organizada";
                }

                if (saldo == 0)
                {
                    return "Saldo zerado. Veja aqui dicas de como economizar um pouco mais no final do mês";
                }

                return $"Você economizou R${saldo:N2} esse mês. Veja aqui dicas de como investir seu dinheiro";
            }

            public void Limpar()
            {
                despesas.Clear();
            }
        }
    }

