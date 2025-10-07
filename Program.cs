namespace Programas_C_;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("----------------Compra-------------------");
        Console.WriteLine("Fale o que o valor de sua compra:");
        double compra = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Tem cupom:");
        double cupom = Convert.ToDouble(Console.ReadLine());

        double resp = Cupom(cupom, compra);
        double cont2 = compra - resp;

        Console.WriteLine($"Sua compra ter á o valor de {cont2}");

    }

    public static double Cupom(double cupom, double compra) {
        double cont = (compra * cupom) / 100;
        return cont;
    }


}
