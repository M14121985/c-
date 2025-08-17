namespace ConsoleApp4;
using System.Numerics;
public class Factoriales
{
    public void factorial(int n)
    {
        Console.WriteLine("**********************************************");
        Console.WriteLine("Calculando factorial");
        int nreferencia = n;
        int factorial = 1;
        for (int i=1; i<=nreferencia; i++)
        {
            factorial *= i;
        }
        
        Console.WriteLine($"El factorial de {nreferencia} es {factorial}");
        Console.WriteLine("**********************************************");


    }


    public BigInteger factorial2(int n )
    {
        
        if (n<=1)
        {
            return 1;

        }
        else
        {   
           
         return  n * factorial2(n - 1);
            
        }
       
    }



    public void factorial3(int n)
    {
        BigInteger factorial = 1;
        int nreferencia = n;
        while (n>=1)
        {
            factorial *= n;
            n--;

        }
        Console.WriteLine($"Calculado con While El factorial de {nreferencia} es {factorial}");


    }
    
    
    
    
    
    
    
    
    
    
}