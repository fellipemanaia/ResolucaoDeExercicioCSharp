namespace atv1_cs;

class Program
{
    static void Main(string[] args)
    {
        // //Facil -1 sem Read
        // int num1=3;
        // Console.WriteLine(num1*2);

        // //Facil -1 com Read
        // Console.WriteLine("Digite um número: ");
        // int num12 = int.Parse(Console.ReadLine());
        // Console.WriteLine("O dobro dele ai: "+ num12*2);

        // //Facil -2 sem Read
        // int n1=4,n2=3;
        // Console.WriteLine(n1+n2);

        // //Facil -2 com Read
        // Console.WriteLine("Digite um número: ");
        // int n12 = int.Parse(Console.ReadLine());
        // Console.WriteLine("Digite um número: ");
        // int n22 = int.Parse(Console.ReadLine());
        // Console.WriteLine("a soma dele ai: "+(n12+n22));

        // //Facil -3 sem Read
        // int div=4;
        // bool result= div % 2==0;
        // Console.WriteLine("Par? "+result+" Impar? "+!result);

        // //Facil -3 com Read
        // Console.WriteLine("Digite um número: ");
        // int div2 = int.Parse(Console.ReadLine());
        // bool result1= div2 % 2==0;
        // Console.WriteLine("Par? "+result1+" Impar? "+!result1);

        // //Facil -4 sem read
        // int numero1=3,numero2=4;
        // bool maior= numero1>numero2;
        // Console.WriteLine("numero1 é maior? "+ maior);
        // Console.WriteLine("numero2 é maior? "+ !maior);
        // Console.WriteLine("São iguais? "+ (numero1==numero2));

        // //Facil -4 com Read
        // Console.WriteLine("Digite um número: ");
        // int numero12 = int.Parse(Console.ReadLine());
        // Console.WriteLine("Digite um número: ");
        // int numero22 = int.Parse(Console.ReadLine());
        // bool maior1= numero12>numero22;
        // Console.WriteLine("numero1 é maior? "+ maior1);
        // Console.WriteLine("numero2 é maior? "+ !maior1);
        // Console.WriteLine("São iguais? "+ (numero12==numero22));

        // //Facil -5 sem read
        // int idade=17;
        // bool maiorDeIdade= idade >= 18;
        // Console.WriteLine("ele é maior de idade? "+ maiorDeIdade);
        // Console.WriteLine("ele é menor de idade? "+ !maiorDeIdade);

        // //Facil -5 com read
        // Console.WriteLine("Digite um número: ");
        // int idade1 = int.Parse(Console.ReadLine());
        // bool maiorDeIdade1= idade1 >= 18;
        // Console.WriteLine("ele é maior de idade? "+ maiorDeIdade1);
        // Console.WriteLine("ele é menor de idade? "+ !maiorDeIdade1);

        // //Médio -1 sem Read
        // float nota1 =2,nota2=3;
        // float media=(nota1+nota2)/2;
        // bool aprov = media >=6;
        // Console.WriteLine("Aprovado? "+aprov+ " Reprovado? "+!aprov);

        // //Médio -1 com Read
        // Console.WriteLine("Digite sua primeira nota: ");
        // float nota12 = float.Parse(Console.ReadLine());
        // Console.WriteLine("Digite sua segunda nota: ");
        // float nota22 = float.Parse(Console.ReadLine());
        // float media1=(nota12+nota22)/2;
        // bool aprov1 = media1 >=6;
        // Console.WriteLine("Aprovado? "+aprov1+ " Reprovado? "+!aprov1);

        // //Médio -2 sem Read
        // int a=48;
        // bool interv= a>=50 && a<=100;
        // Console.WriteLine("Dentro do intervalo? "+interv+" Fora do Intervalo? "+ !interv);

        // //Médio -2 com Read
        // Console.WriteLine("Digite um número: ");
        // int a1 = int.Parse(Console.ReadLine());
        // bool interv1= a1>=50 && a1<=100;
        // Console.WriteLine("Dentro do intervalo? "+interv1+" Fora do Intervalo? "+ !interv1);

        // //Médio -3 sem read Sem IF
        // decimal valor=800M;
        // decimal valorFinal= valor * 0.90M;
        // Console.WriteLine("Valor com Desconto: "+ valorFinal);

        // //Médio -3 com read sem IF
        // Console.WriteLine("Digite um valor: ");
        // decimal valor1 = decimal.Parse(Console.ReadLine);
        // decimal valorFinal1= valor1 * 0.90M;
        // Console.WriteLine("Valor com Desconto: "+ valorFinal1);


        // //Médio -4 sem read
        // int medio4=1;
        // Console.WriteLine("Negativo?:"+(medio4<0)+" , Positivo? "+(medio4>0)+", Zero? "+(medio4==0));

        // //Médio -4 com read
        // Console.WriteLine("Digite um número: ");
        // int medio42 = int.Parse(Console.ReadLine());
        // Console.WriteLine("Negativo?: "+(medio42<0)+" , Positivo? "+(medio42>0)+", Zero? "+(medio42==0));

        // //Médio -5 sem read
        // int medio5=18;
        // bool voto= medio5>=16;
        // Console.WriteLine("Pode votar? "+voto);

        // //Médio -5 com read
        // Console.WriteLine("Digite sua idade: ");
        // int medio51 = int.Parse(Console.ReadLine());
        // bool voto1= medio51>=16;
        // Console.WriteLine("Pode votar? "+voto1);
    

        // //Dificil 1
        // Console.WriteLine("Digite o usuario: ");
        // string usuariodig =Console.ReadLine();
        // Console.WriteLine("Digite a senha: ");
        // string senhadig = Console.ReadLine();
        // Console.WriteLine("O Login foi bem sucedido? "+ (usuariodig=="admin" && senhadig=="1234"));

        // //Dificil 2
        // int dificil21=75,dificil22=75,dificil23=74;
        // Console.WriteLine("Primeiro é maior:"+(dificil21 >= dificil22 && dificil21>=dificil23));
        // Console.WriteLine("Segundo é maior:"+(dificil22 >= dificil21 && dificil22>=dificil23));
        // Console.WriteLine("Terceiro é maior:"+(dificil23 >= dificil22 && dificil23>=dificil21));
        // Console.WriteLine("São iguais:"+(dificil21 == dificil22 && dificil21==dificil23));


        // //Dificil 3
        // decimal salario=1500M;
        // decimal aumento10= salario *1.10M;
        // decimal aumento20= salario *1.20M;
        // Console.WriteLine("Salario com 10%: "+aumento10);
        // Console.WriteLine("Salario com 20%: "+aumento20);

        // Console.WriteLine("Recebe 10%"+(salario > 2000));
        // Console.WriteLine("Recebe 20%"+(salario <= 2000));
        
        // //Dificil 4
        // Console.WriteLine("Digite um ano: ");
        // int ano=int.Parse(Console.ReadLine());
        // Console.WriteLine("É bissexto? "+(ano % 4==0 && (ano%100!=0 && ano%400==0)));

        // //Dificil 5
        // Console.WriteLine("Digite sua idade: ");
        // int dificil5=int.Parse(Console.ReadLine());
        // Console.WriteLine("Possui convite? (T)Sim, (F)Não");
        // string convite= Console.ReadLine();
        // Console.WriteLine("Pode entrar? "+(convite=="T" && dificil5>=18));
    }
}
