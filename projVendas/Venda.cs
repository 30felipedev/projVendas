using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projVendas
{
    internal class Venda
    {
        private int qtde;
        private double valor;

        public int Qtde { get => qtde; set => qtde = value; }
        public double Valor { get => valor; set => valor = value; }

        public Venda(int qtde, double valor)
        {
            this.Qtde = qtde;
            this.Valor = valor;
        }
        public Venda() : this(0, 0) { }

        public double valorMedio()
        {
            return (this.Qtde > 0) ? this.Valor / this.Qtde : 0;
        }

        public override string ToString()
        {
            return "Qtde: " + this.Qtde + " - Valor: " + this.Valor.ToString("F2") + '\n';
        }
    }
}
