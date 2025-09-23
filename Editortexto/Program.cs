using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Editortexto
{
    internal class Program
    {

        static int ExibirMenu()
        {
            Console.WriteLine("Editor de Texto");
            Console.WriteLine(" Abrir/Criar um arquivo (1)");
            Console.WriteLine(" Exibir texto do arquivo (2)");
            Console.WriteLine("Gravar um texto no arquivo (3)");
            Console.WriteLine(" Gravar um novo texto no arquivo (4)");
            Console.WriteLine("Sair (5)");
            Console.Write("Digite a opção desejada: ");
            int op = Convert.ToInt32(Console.ReadLine());
            return op;

        }
        static void ExibirTexto(string arquivo)
        {
            try
            {
                string line = "";
                StreamReader sr = new StreamReader(arquivo);
                line = sr.ReadLine();
                while (line != null)
                {
                    Console.WriteLine(line);
                    line = sr.ReadLine();
                }
                sr.Close();
                Console.ReadLine();

            }
            catch (Exception e)
            {
                Console.WriteLine("Ocorreu um erro: " + "Arquivo em branco ou nao existe!");

            }
        }
        static void GravarTexto(string arquivo, string texto, bool incrementar)
        {
            try
            {
                StreamWriter sw = new StreamWriter(arquivo, incrementar);
                sw.WriteLine(texto);
                sw.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Ocorreu um erro: " + e.Message);
                Console.ReadKey();
            }
        }
        static void Main(string[] args)
        {
            int op = 0;
            string arquivo ="";
            string texto = "";
            while (op != 5) 
            {
                op = ExibirMenu();
                switch (op)
                {
                    case 1:
                        Console.Write("Digite o nome do arquivo: ");  
                        arquivo = Console.ReadLine();
                        break;
                    case 2:
                        ExibirTexto(arquivo);
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Informe o texto:");
                        texto = Console.ReadLine();
                        GravarTexto(arquivo, texto, false);
                        break;
                    case 4:
                        Console.Write("Informe o texto:");
                        texto = Console.ReadLine();
                        GravarTexto(arquivo, texto, true);
                        break;
                }

            }

        }
    }
}
