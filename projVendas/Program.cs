using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projVendas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vendedores osVendedores = new Vendedores(10);
            int opcao;

            do
            {
                Console.WriteLine("\n0 - Sair");
                Console.WriteLine("1 - Cadastrar vendedor");
                Console.WriteLine("2 - Consultar vendedor");
                Console.WriteLine("3 - Excluir vendedor");
                Console.WriteLine("4 - Registrar venda");
                Console.WriteLine("5 - Listar vendedores");
                Console.Write("Opcao: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        break;

                    case 1:
                        cadastrarVendedor(osVendedores);
                        break;

                    case 2:
                        consultarVendedor(osVendedores);
                        break;

                    case 3:
                        excluirVendedor(osVendedores);
                        break;

                    case 4:
                        registrarVenda(osVendedores);
                        break;

                    case 5:
                        listarVendedores(osVendedores);
                        break;

                    default:
                        Console.WriteLine("Opcao invalida!");
                        break;
                }

            } while (opcao != 0);
        }

        static void cadastrarVendedor(Vendedores osVendedores)
        {
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Percentual de comissao: ");
            double percComissao = double.Parse(Console.ReadLine());

            Vendedor vendedor = new Vendedor(id, nome, percComissao);

            if (osVendedores.addVendedor(vendedor))
            {
                Console.WriteLine("Vendedor cadastrado com sucesso!");
            }
            else
            {
                Console.WriteLine("Limite de vendedores atingido!");
            }
        }

        static void consultarVendedor(Vendedores osVendedores)
        {
            Console.Write("Id do vendedor: ");
            int id = int.Parse(Console.ReadLine());

            Vendedor vendedor = osVendedores.searchVendedor(new Vendedor(id, "", 0));

            if (vendedor != null)
            {
                int diasComVenda = 0;
                double somaMedias = 0;

                foreach (Venda venda in vendedor.AsVendas)
                {
                    if (venda != null)
                    {
                        diasComVenda++;
                        somaMedias += venda.valorMedio();
                    }
                }

                double valorMedioDiario = (diasComVenda > 0) ? somaMedias / diasComVenda : 0;

                Console.WriteLine("Id: " + vendedor.Id);
                Console.WriteLine("Nome: " + vendedor.Nome);
                Console.WriteLine("Valor total das vendas: " + vendedor.valorVendas().ToString("F2"));
                Console.WriteLine("Valor da comissao: " + vendedor.valorComissao().ToString("F2"));
                Console.WriteLine("Valor medio das vendas diarias: " + valorMedioDiario.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Vendedor nao encontrado!");
            }
        }

        static void excluirVendedor(Vendedores osVendedores)
        {
            Console.Write("Id do vendedor: ");
            int id = int.Parse(Console.ReadLine());

            Vendedor vendedor = osVendedores.searchVendedor(new Vendedor(id, "", 0));

            if (vendedor != null)
            {
                if (osVendedores.delVendedor(vendedor))
                {
                    Console.WriteLine("Vendedor excluido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Vendedor possui vendas registradas e nao pode ser excluido!");
                }
            }
            else
            {
                Console.WriteLine("Vendedor nao encontrado!");
            }
        }

        static void registrarVenda(Vendedores osVendedores)
        {
            Console.Write("Id do vendedor: ");
            int id = int.Parse(Console.ReadLine());

            Vendedor vendedor = osVendedores.searchVendedor(new Vendedor(id, "", 0));

            if (vendedor != null)
            {
                Console.Write("Dia (1 a 31): ");
                int dia = int.Parse(Console.ReadLine());
                Console.Write("Quantidade de vendas: ");
                int qtde = int.Parse(Console.ReadLine());
                Console.Write("Valor total das vendas: ");
                double valor = double.Parse(Console.ReadLine());

                vendedor.registrarVenda(dia, new Venda(qtde, valor));
                Console.WriteLine("Venda registrada com sucesso!");
            }
            else
            {
                Console.WriteLine("Vendedor nao encontrado!");
            }
        }

        static void listarVendedores(Vendedores osVendedores)
        {
            double totalVendas = 0;
            double totalComissao = 0;

            foreach (Vendedor vendedor in osVendedores.OsVendedores)
            {
                if (vendedor != null)
                {
                    Console.WriteLine(vendedor.Id + " - " + vendedor.Nome + " - " +
                        vendedor.valorVendas().ToString("F2") + " - " +
                        vendedor.valorComissao().ToString("F2"));

                    totalVendas += vendedor.valorVendas();
                    totalComissao += vendedor.valorComissao();
                }
            }

            Console.WriteLine("Total de vendas: " + totalVendas.ToString("F2"));
            Console.WriteLine("Total de comissao: " + totalComissao.ToString("F2"));
        }
    }
}
