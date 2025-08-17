namespace ConsoleApp4;

public class Listas
{
    public List<int> pares(List<int> numeros)
    {
        return numeros.Where(i=>i%2==0).ToList();


    }




    public List<int> pares2(List<int> nums)
    {
        //creo lista vacia y despues de recorrer la lista con foreach si es par lo agrego a la lista
        List<int> pares = new List<int>();
        nums.ForEach(n =>
        {
            if (n%2==0)
            {
                pares.Add(n);
            }
        });



        return pares;

    }
    
    
    
    
}