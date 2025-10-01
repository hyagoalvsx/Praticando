/*Aluno a = new Aluno();

a.NomeSet("Hyago");
a.MediaSet(9);
Console.WriteLine(a.GetResultado());

Console.WriteLine("");

Aluno a2 = new Aluno();

a2.NomeSet("Maria");
a2.MediaSet(7);
Console.WriteLine(a2.GetResultado());
*/

/*Banco b = new Banco();
b.NomeSet("José");
b.DepositarSet(150);
b.SacarSet(50);

Console.WriteLine(b.DepositarGet());
Console.WriteLine(b.SacarGet());
b.SaldoGet();
*/

Banco b = new Banco();
Console.WriteLine("Bem vindo ao Banco!");
Console.Write("\nDigite o seu nome: ");
string nome = Console.ReadLine();

b.NomeSet(nome);

int opc;
do
{
    Console.WriteLine("\nMenu inicial");
    Console.WriteLine("1 - Depositar ");
    Console.WriteLine("2 - Mostrar Saldo");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("0 - Sair");
    Console.Write("\nFaça sua escolha: ");
    opc = Convert.ToInt32(Console.ReadLine());



    if (opc == 1)
    {
        Console.WriteLine("Digite o valor que vc quer depositar: ");
        int depositar = Convert.ToInt32(Console.ReadLine());
        b.DepositarSet(depositar);
        b.DepositarGet();
    }
    else if (opc == 2)
    {
        b.SaldoGet();
    }
    else if (opc == 3)
    {
        Console.WriteLine("Digite o valor que vc quer sacar: ");
        int sacar = Convert.ToInt32(Console.ReadLine());
        b.SacarSet(sacar);
        b.SacarGet();
    }
    else if (opc == 0)
    {
        Console.WriteLine("Saindo...");
    }
    else
    {

        Console.WriteLine("Opção Invalida!");

    }

} while (opc != 0);