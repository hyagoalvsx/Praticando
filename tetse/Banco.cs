public class Banco
{
    private string nome;
    private double saldo;
    private int valorDepositar;
    private int valorSacar;

    public void NomeSet(string nomeBanco)
    { 
      nome = nomeBanco;
    }
    public string NomeGet()
    { 

      return nome;
    }
    public void SaldoSet(double saldoBanco)
    {
        saldo = saldoBanco;
    }
    public double SaldoGet()
    {
        Console.WriteLine($"O saldo de {nome} é: {saldo}" );
      return saldo;
    }

    public void DepositarSet(int depositarBanco)
    {
        saldo += depositarBanco;
        valorDepositar = depositarBanco;
    }

    public int DepositarGet()
    {
        Console.WriteLine($"{nome} depositou : {valorDepositar}");
        return valorDepositar;
    }
    public void SacarSet(int sacarBanco)
    {
        saldo -= sacarBanco;
        valorSacar = sacarBanco;
    }

    public int SacarGet()
    {
        Console.WriteLine($"{nome} sacou : {valorSacar}");
        return valorSacar;
    }


}