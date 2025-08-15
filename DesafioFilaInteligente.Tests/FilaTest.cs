namespace DesafioFilaInteligente.Tests;

public class FilaTest
{
    [Fact]
    public void EnfileirarTeste()
    {
        Cliente cliente = new Cliente();
        cliente.Nome = "Teste";
        cliente.Senha = Senha.Normal;
        
        Sistema.Enfileirar(cliente);
    }

    [Fact]
    public void ListarTeste()
    {
        Cliente c1 = new Cliente();
        c1.Nome = "Teste";
        c1.Senha = Senha.Normal;
        
        Cliente c2 = new Cliente();
        c1.Nome = "Teste2";
        c1.Senha = Senha.Prioritaria;
        
        Sistema.Enfileirar(c1);
        Sistema.Enfileirar(c2);
        
        Sistema.Listar();
    }

    [Fact]
    public void ChamarTeste()
    {
        Cliente c1 = new Cliente();
        c1.Nome = "Teste";
        c1.Senha = Senha.Normal;
        
        Cliente c2 = new Cliente();
        c1.Nome = "Teste2";
        c1.Senha = Senha.Prioritaria;
        
        Sistema.Enfileirar(c1);
        Sistema.Enfileirar(c2);
        
        Sistema.Chamar();
        Sistema.Chamar();
        Sistema.Chamar();
    }
}