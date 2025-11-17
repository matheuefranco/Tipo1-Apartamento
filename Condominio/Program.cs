namespace Condominio
{
    class Program
    {
        static void addApartamento(List<Apartamento> listaDeApartamentos)
        {
            Apartamento novoApto = new Apartamento();
            Console.WriteLine("*** Cadastro de Apartamento ***");
            Console.Write("Nome do Responsável: ");
            novoApto.nomeResponsavel = Console.ReadLine();
            Console.Write("Número do Apartamento: ");
            novoApto.numeroApartamento = int.Parse(Console.ReadLine());
            Console.Write("Área do Apartamento (m²): ");
            novoApto.area = double.Parse(Console.ReadLine());
            Console.Write("Número de Moradores: ");
            novoApto.numeroMoradores = int.Parse(Console.ReadLine());
            Console.Write("Valor do Condomínio: R$ ");
            novoApto.valorCondominio = double.Parse(Console.ReadLine());
            listaDeApartamentos.Add(novoApto);
            Console.WriteLine("Apartamento cadastrado com sucesso!");
        }

        static void listarApartamentos(List<Apartamento> listaDeApartamentos)
        {
            Console.WriteLine("*** Lista de Apartamentos ***");
            foreach (Apartamento apto in listaDeApartamentos)
            {
                Console.WriteLine($"Apartamento {apto.numeroApartamento}:");
                Console.WriteLine($"  Responsável: {apto.nomeResponsavel}");
                Console.WriteLine($"  Área: {apto.area} m²");
                Console.WriteLine($"  Número de Moradores: {apto.numeroMoradores}");
                Console.WriteLine($"  Valor do Condomínio: R$ {apto.valorCondominio:F2}");
                Console.WriteLine();
            }
        }


        static void salvarDados(List<Apartamento> listaDeApartamentos, string nomeArquivo)
        {
            StreamWriter writer = new StreamWriter(nomeArquivo);
            foreach (Apartamento apto in listaDeApartamentos)
            {
                writer.WriteLine($"{apto.nomeResponsavel};{apto.numeroApartamento};{apto.area};{apto.numeroMoradores};{apto.valorCondominio:F2}");
            }
            writer.Dispose();
            Console.WriteLine("Dados salvos com sucesso!");
        }

        static void carregarDados(List<Apartamento> listaDeApartamentos, string nomeArquivo)
        {
            if (File.Exists(nomeArquivo))
            {
                string[] linhas = File.ReadAllLines(nomeArquivo);
                foreach (string linha in linhas)
                {
                    string[] campos = linha.Split(';');
                    Apartamento apto = new Apartamento();
                    apto.nomeResponsavel = campos[0];
                    apto.numeroApartamento = int.Parse(campos[1]);
                    apto.area = double.Parse(campos[2]);
                    apto.numeroMoradores = int.Parse(campos[3]);
                    apto.valorCondominio = double.Parse(campos[4]);
                    listaDeApartamentos.Add(apto);
                }
                Console.WriteLine("Dados carregados com sucesso!");
            }
            else
            {
                Console.WriteLine("Arquivo não encontrado :(");
            }
        }

        static int menu()
        {
            Console.WriteLine("*** Sistema de Cadastro de Apartamentos ***");
            Console.WriteLine("1 - Cadastrar Apartamento");
            Console.WriteLine("2 - Mostrar Apartamentos");
            Console.WriteLine("0 - Sair");
            int op = int.Parse(Console.ReadLine());
            return op;
        }

        static void Main()
        {
            List<Apartamento> listaDeApartamentos = new List<Apartamento>();
            carregarDados(listaDeApartamentos, "apartamentos.txt");
            int op;
            do
            {
                op = menu();
                switch (op)
                {
                    case 1:
                        addApartamento(listaDeApartamentos);
                        break;
                    case 2:
                        listarApartamentos(listaDeApartamentos);
                        break;
                    case 0:
                        Console.WriteLine("Saindo...");
                        salvarDados(listaDeApartamentos, "apartamentos.txt");
                        break;
                }
                Console.ReadKey();
                Console.Clear();
            } while (op != 0);
        }
    }
}
