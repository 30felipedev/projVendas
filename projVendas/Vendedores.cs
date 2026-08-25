using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projVendas
{
    internal class Vendedores
    {
        private Vendedor[] osVendedores;
        private int max;
        private int qtde;

        public int Max { get => max; }
        public int Qtde { get => qtde; }
        internal Vendedor[] OsVendedores { get => osVendedores; }

        public Vendedores(int max)
        {
            this.max = max;
            this.qtde = 0;
            this.osVendedores = new Vendedor[max];
        }

        public bool addVendedor(Vendedor v)
        {
            bool podeAdicionar = (this.qtde < this.max);
            if (podeAdicionar)
            {
                this.osVendedores[this.qtde++] = v;
            }
            return podeAdicionar;
        }

        public bool delVendedor(Vendedor v)
        {
            bool removido = false;
            int i = 0;
            while (i < this.qtde && !this.osVendedores[i].Equals(v))
            {
                ++i;
            }
            if (i < this.qtde && this.osVendedores[i].valorVendas() == 0)
            {
                for (int j = i; j < this.qtde - 1; j++)
                {
                    this.osVendedores[j] = this.osVendedores[j + 1];
                }
                this.qtde--;
                removido = true;
            }
            return removido;
        }

        public Vendedor searchVendedor(Vendedor v)
        {
            Vendedor vendedorAchado = null;

            int i = 0;
            while (i < this.qtde && this.osVendedores[i].Id != v.Id)
            {
                ++i;
            }
            if (i < this.qtde)
            {
                vendedorAchado = this.osVendedores[i];
            }
            return vendedorAchado;
        }

        public double valorVendas()
        {
            double total = 0;
            for (int i = 0; i < this.qtde; i++)
            {
                total += this.osVendedores[i].valorVendas();
            }
            return total;
        }

        public double valorComissao()
        {
            double total = 0;
            for (int i = 0; i < this.qtde; i++)
            {
                total += this.osVendedores[i].valorComissao();
            }
            return total;
        }
    }
}
