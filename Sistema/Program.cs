using System;

class Program
{
    static void Main()
    {
        PacienteCRUD crud = new PacienteCRUD();
        int opcao = 0;

        while (opcao != 5)
        {
            Console.WriteLine("=== SISTEMA DO HOSPITAL ===");
            Console.WriteLine("1 - Cadastrar Paciente");
            Console.WriteLine("2 - Listar Pacientes");
            Console.WriteLine("3 - Atender (remover primeiro da fila)");
            Console.WriteLine("4 - Alterar Dados (pelo nome)");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                Paciente p = new Paciente();

                Console.Write("Nome: ");
                p.Nome = Console.ReadLine();

                Console.Write("Sintoma: ");
                p.Sintoma = Console.ReadLine();

                Console.Write("Tipo (P ou N): ");
                p.Tipo = Console.ReadLine().ToUpper();
                if (p.Tipo != "P" && p.Tipo != "N") p.Tipo = "N";

                crud.Cadastrar(p);
                Console.WriteLine("Paciente cadastrado!\n");
            }
            else if (opcao == 2)
            {
                Console.WriteLine("=== LISTA ===");
                crud.Listar();
                Console.WriteLine();
            }
            else if (opcao == 3)
            {
                crud.RemoverPrimeiroDaFila();
                Console.WriteLine("Primeiro da fila atendido!\n");
            }
            else if (opcao == 4)
            {
                Console.Write("Nome do paciente que deseja alterar: ");
                string nomeOriginal = Console.ReadLine();

                Console.Write("Novo nome: ");
                string novoNome = Console.ReadLine();

                Console.Write("Novo sintoma: ");
                string novoSintoma = Console.ReadLine();

                Console.Write("Novo tipo (P/N): ");
                string novoTipo = Console.ReadLine().ToUpper();
                if (novoTipo != "P" && novoTipo != "N") novoTipo = "N";

                crud.AlterarPorNome(nomeOriginal, novoNome, novoSintoma, novoTipo);

                Console.WriteLine("Dados alterados!\n");
            }
        }
    }
}