namespace ConsoleApp4;

public class Suma
{
    public string sumar(params int[] numeros)
    {
        int suma = 0;
        string resultado = "";
        for (int i=0; i<numeros.Length;i++)
        {
            suma += numeros[i];

        }

        resultado = $"El resultado de la suma total de argumentos pasados es {suma}";
        return resultado;
        



    }
    
    
    
    
    
    
    
    
    
    
    
}