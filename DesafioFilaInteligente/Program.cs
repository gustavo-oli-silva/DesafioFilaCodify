using DesafioFilaInteligente;

REPL:
Console.Write(">");
string input = Console.ReadLine()!;

input = input.ToLower();

switch (input)
{
    case "chamar":
        Sistema.Chamar();
        break;
    case "fila":
        Sistema.Listar();
        break;
}

if (input.StartsWith("gerar"))
{
    string[] inputParams = input.Split(" ");

    if (inputParams.Length != 3)
    {
        Console.WriteLine("gerar [prioridade] [nome]");
        goto REPL;
    }

    switch (inputParams[1])
    {
        case "prioritaria":
            Cliente prioridade = new Cliente
            {
                Nome = inputParams[2],
                Senha = Senha.Prioritaria
            };
            
            Sistema.Enfileirar(prioridade);
            break;
        case "normal":
            Cliente normal = new Cliente
            {
                Nome = inputParams[2],
                Senha = Senha.Normal
            };
            
            Sistema.Enfileirar(normal);
            break;
        default:
            Console.WriteLine("a prioridade deve ser 'normal' ou 'prioritaria'");
            break;
    }
}

if (!(input == "sair"))
{
    goto REPL;
}

Console.WriteLine("PROGRAMA ENCERRADO!");