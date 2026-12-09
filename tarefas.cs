List<string> tarefas = [];
List<bool> concluidas = [];

bool exec = true;

do
{
    Console.Clear();
    System.Console.WriteLine("==== LISTA DE TAREFAS ====");
    System.Console.WriteLine("1- Adicionar | 2- Listar | 3- Concluir | 4- Remover | 0- Sair");

    string entrada = Console.ReadLine();

    // entrada do comando
    if (int.TryParse(entrada, out int numero) && 0 <= numero && numero <= 4)
    {
        System.Console.WriteLine($"Escolha: {numero}");
    }
    else
    {
        System.Console.WriteLine($"Escolha: {entrada}");
        System.Console.WriteLine("Opção inválida. Digite um número do menu.");
        System.Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
        continue;
    }

    if (numero == 0)
    {
        exec = false;
    }
    else if (numero == 1)
    {
        System.Console.Write("Adicionar a lista de tarefas: ");
        string tarefa = Console.ReadLine();
        tarefas.Add(tarefa);
        concluidas.Add(false); // toda tarefa começa não concluída
    }
    else if (numero == 2)
    {
        if (tarefas.Count == 0)
        {
            System.Console.WriteLine("Nenhuma tarefa na lista.");
        }
        for (int j = 0; j < tarefas.Count; j++)
        {
            string marca = concluidas[j] ? "x" : " ";
            System.Console.WriteLine($"{j + 1}. [{marca}] {tarefas[j]}");
        }
    }
    else if (numero == 3)
    {
        for (int j = 0; j < tarefas.Count; j++)
        {
            string marca = concluidas[j] ? "x" : " ";
            System.Console.WriteLine($"{j + 1}. [{marca}] {tarefas[j]}");
        }

        System.Console.Write("Qual tarefa você deseja alterar o status? ");

        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n < 1 || n > tarefas.Count)
        {
            System.Console.WriteLine("Opção inválida. Digite um número da lista: ");
        }

        concluidas[n - 1] = !concluidas[n - 1]; // inverte as marcações
        System.Console.WriteLine("Status alterado!");
        System.Console.WriteLine();
    }
    else if (numero == 4)
    {
        System.Console.Write("Qual tarefa deseja remover da lista? ");
        string remover = Console.ReadLine();

        int n;
        if (int.TryParse(remover, out n) && n >= 1 && n <= tarefas.Count)
        {
            tarefas.RemoveAt(n - 1);
            concluidas.RemoveAt(n - 1);
            System.Console.WriteLine("Tarefa removida.");
        }
        else
        {
            System.Console.WriteLine("Opção inválida. Digite um número da lista: ");
        }
    }
    if (exec)
    {
        System.Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
} while (exec == true);

System.Console.WriteLine("O programa terminou!");