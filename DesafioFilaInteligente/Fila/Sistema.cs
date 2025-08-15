namespace DesafioFilaInteligente;

public static class Sistema
{
    private static List<Cliente> _clientes = [];
    private static Turno _turno = Turno.DuplaPrioridade;

    public static void Enfileirar(Cliente cliente)
    {
        _clientes.Add(cliente);
    }

    public static void Listar()
    {
        if (_clientes.Count == 0)
        {
            Console.WriteLine("ERROR: FILA VÁZIA, TENTE NOVAMENTE MAIS TARDE");
            return;
        }
        
        int count = 0;
        Console.Write("=>");
        Listar:
        Console.Write($" {_clientes[count].Nome}, ");

        count++;
        if (count < _clientes.Count)
        {
            goto Listar;
        }

        Console.WriteLine();
    }

    public static void Chamar()
    {
        if (_clientes.Count == 0)
        {
            Console.WriteLine("ERROR: FILA VÁZIA, TENTE NOVAMENTE MAIS TARDE");
            return;
        }

        bool existsNormal = ExisteNormal();
        bool existsPrioridade = ExistePrioridade();

        if (existsNormal == true && existsPrioridade == false)
        {
            ProcurarNormal();
            return;
        }

        if (existsNormal == false && existsPrioridade == true)
        {
            ProcurarPrioridade();
            return;
        }

        if (_turno == Turno.DuplaPrioridade)
        {
            int count = 0;
            DuplaPrioridade:
            ProcurarPrioridade();
            count++;
            if (count < 2)
            {
                goto DuplaPrioridade;
            }
            
            _turno = Turno.Normal;

            return;
        }

        if (_turno == Turno.Normal)
        {
            ProcurarNormal();
            
            _turno = Turno.Prioridade;
            return;
        }

        if (_turno == Turno.Prioridade)
        {
            ProcurarPrioridade();

            _turno = Turno.DuploNormal;
            return;
        }

        if (_turno == Turno.DuploNormal)
        {
            int count = 0;
            DuploNormal:
            ProcurarNormal();
            count++;
            if (count < 2)
            {
                goto DuploNormal;
            }
            
            _turno = Turno.DuplaPrioridade;
        }
    }

    private static void ProcurarPrioridade()
    {
        int count = 0;
        
        ProcurarPrioridade:
        Cliente cliente = _clientes[count];

        if (cliente.Senha == Senha.Prioritaria)
        {
            Console.WriteLine($"=> {cliente.Nome} ({cliente.Senha})");
            _clientes.Remove(cliente);
            return;
        }

        count++;
        if (count < _clientes.Count)
        {
            goto ProcurarPrioridade;
        }
    }

    private static void ProcurarNormal()
    {
        int count = 0;
        
        ProcurarNormal:
        Cliente cliente = _clientes[count];

        if (cliente.Senha == Senha.Normal)
        {
            Console.WriteLine($"=> {cliente.Nome} ({cliente.Senha})");
            _clientes.Remove(cliente);
            return;
        }

        count++;
        if (count < _clientes.Count)
        {
            goto ProcurarNormal;
        }
    }

    private static bool ExistePrioridade()
    {
        int count = 0;
        ExistePrioridade:
        Cliente cliente = _clientes[count];
        if (cliente.Senha == Senha.Prioritaria)
        {
            return true;
        }

        count++;
        if (count < _clientes.Count)
        {
            goto ExistePrioridade;
        }

        return false;
    }
    
    private static bool ExisteNormal()
    {
        int count = 0;
        ExisteNormal:
        Cliente cliente = _clientes[count];
        if (cliente.Senha == Senha.Normal)
        {
            return true;
        }

        count++;
        if (count < _clientes.Count)
        {
            goto ExisteNormal;
        }

        return false;
    }
}