public class Aluno
{
    private string nome { get; set; }
    private double media { get; set; }
    private string resultado { get; }

    public void NomeSet(string nomeAluno)
    {  
        this.nome = nomeAluno;
    }

    public string NomeGet()
    { 
        return nome;
    }
    public void MediaSet(double mediaAluno)
    { 
        this.media = mediaAluno; 
    }

    public double MediaGet()
    {
        
        return media;
    }

    public string GetResultado()
    {
        Console.WriteLine($"o aluno(a) {nome} obteve uma media de {media}!");
        return resultado;
    }

}