using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projVendas
{
    internal class Vendedor
    {
        private int id;
        private string nome;
        private double percComissao;
        private Venda[] asVendas;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public double PercComissao { get => percComissao; set => percComissao = value; }
        internal Venda[] AsVendas { get => asVendas; }

        public Vendedor(int id, string nome, double percComissao)
        {
            this.Id = id;
            this.Nome = nome;
            this.PercComissao = percComissao;
            this.asVendas = new Venda[31];
        }
        public Vendedor() : this(0, "", 0) { }

        public void registrarVenda(int dia, Venda venda)
        {
            this.asVendas[dia - 1] = venda;
        }

        public double valorVendas()
        {
            double total = 0;
            foreach (Venda v in this.asVendas)
            {
                if (v != null)
                {
                    total += v.Valor;
                }
            }
            return total;
        }

        public double valorComissao()
        {
            return this.valorVendas() * this.PercComissao / 100;
        }

        public override string ToString()
        {
            return this.Id.ToString() + " - " + this.Nome + '\n';
        }

        public override bool Equals(object obj)
        {
            return this.Id.Equals(((Vendedor)obj).Id);
        }
    }
}
