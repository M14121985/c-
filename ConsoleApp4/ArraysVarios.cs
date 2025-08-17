namespace ConsoleApp4;
using System.Linq;
public class ArraysVarios
{

    public void filtrado(int[] numeros)
    {
       //filtrar numeros mayores a 5
       Console.WriteLine("**********************************************");
       Console.WriteLine("Filtrando numeros mayores a 5");
       
       List<int>mayores=(numeros.Where(n=>n>5)).ToList();

       mayores.ForEach(i=>{Console.WriteLine(i);});
       Console.WriteLine("**********************************************");


    }
    
    
    
}