namespace ConsoleApp4;

public class NumeroMayor
{
/**
 * Metodo que recibe un array de enteros y devuelve el mayor
 * @param numeros
 * 
 */

    public void mayor(int[] numeros)
    {
        int mayor = numeros[0];
        //recorremos array con for
        for (int i=1; i<numeros.Length; i++)
        {
            if (numeros[i]>mayor)
            {
                mayor = numeros[i];
            }
            
        }
        
        Console.WriteLine($"El numero mayor del array es --> {mayor}");


    }

    public void mayorforeach(List<int> numeros)
    {
        int mayor = numeros[0];
        numeros.ForEach(n =>
            {
                if (n > mayor)
                {
                    mayor = n;
                }
                
            }
            );
        Console.WriteLine($"Este resultado es con ForEach el numero mayor del array es --> {mayor}");

    }
    
    
    
    
    
    
    
    
    
    
    
    
    /*
     *         public void mayor(List<int>numeros)
        {
    
    
            int mayor=numeros[0];
            Console.WriteLine($"El número Mayor al inicio es --> {mayor}");
            numeros.ForEach(n=>{
                if (n > mayor)
                {
                    mayor = n;
        
                }
    
    
        
            }    );
    
            Console.WriteLine($"Mayor numero --> {mayor}");
    
        }
     */
    
    
    
    
    
    
    
}