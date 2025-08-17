// See https://aka.ms/new-console-template for more information
namespace ConsoleApp4
{

    public class Program
    {

        public static void Main(String[] args)
        {
            Program programa=new Program();
            //numero mas grabde y mas pequeño 

            List<int>numeros3=new List<int>{1,78,2,34,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,-56,-633};
            programa.mayor(numeros3);
            programa.menor(numeros3);
            programa.varios();
            //instanciamos clase Suma

            Suma suma = new Suma();
            Console.WriteLine(suma.sumar(new int[] { 45, 69, 32, 478, 45555, 98, 74, 12256 }));
            //instanciamos clase NumeroMayor
            NumeroMayor numeroMayor = new NumeroMayor();
            numeroMayor.mayor(new int[]{78,98,123,789,45666,123,45,65,32,1,2,3,5,56,8,7,100000});
            numeroMayor.mayorforeach(new List<int>{ 1,23,56,789,12,456,66666,5600000 });
            //instanciamos factoriales

            Factoriales factoriales = new Factoriales();
            factoriales.factorial(5);
            Console.WriteLine(factoriales.factorial2(50));
            factoriales.factorial3(10);
            
            
            //instancia ArraysVarios

            ArraysVarios arrayVarios = new ArraysVarios();
            arrayVarios.filtrado(new int[]{45,6,89,7,5,4,1,2,3,0,2,6,9,7});
            
            //instanciamos Listas

            Listas listas = new Listas();
            List<int>numerosvarios=new List<int>{1,2,3,4,5,6,7,8,9,10,11,212,12,13,14,15,16,17,18,19,20,21,22,23,24,25};
            Console.WriteLine($"Lista de Pares --> { string.Join(",",listas.pares(numerosvarios)) }");
            Console.WriteLine(string.Join(",",listas.pares2(new List<int>{12,45,69,99,789,3647,1,23,22,20,14,18,50,60,30})));
            //otra forma gurdar la fn en variable
            List<int> pares = new List<int>(listas.pares2(new List<int>{45,60,30,20,21,22,23,24,25,26,27,28,29,40,41,42,43,44,45,46,47,48,49,50}));
            foreach (int i in pares)
            {
                Console.WriteLine($"Recorrido de Lista con ForEach --> {i}");
            }

        }




        public void varios()
        {
            
            
            
            Console.WriteLine("Hello, World!");

            string[] a = new string[10];
            a[0] = "1";
            a[1]="2";
            a[2]="3";
            a[3]="4";
            a[4]="5";
            a[5]="6";
            a[6]="7";
            a[7]="8";
            a[8]="9";
            a[9]="10";
            a.ToList().ForEach(elemento=>Console.WriteLine(elemento));

            List<string> nombre=new List<string>();
            nombre.Add("Matias");
            nombre.Add("Juan");
            nombre.Add("Pedro");
            nombre.Add("Maria");
            nombre.Add("Jose");
            nombre.Add("Ana");
            nombre.Add("Paco");
            nombre.Add("Juan Palomo");
            nombre.Add("Palomeque");
            nombre.ForEach(e=>Console.WriteLine($"Recorrido de Lista con ForEach --> {e}"));

            List<string>z=new List<string>{"1","2","3","4","5","6","7","8","9","10"};
            z.ForEach(e=>Console.WriteLine($"Recorrido de Listas con ForEach --> {e}"));
            //recorremos con for
            for (int i=0;i<nombre.Count;i++)
            {
                Console.WriteLine($"Lista Recorrida con for--> {nombre[i]}");
            }



            //numero mas grabde y mas pequeño 

            List<int>numeros3=new List<int>{1,78,2,34,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,-56,-633};

        }
        
    
        public void mayor(List<int>numeros)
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




        public void menor(List<int> numeros)
        {
            int menor=numeros[0];
            Console.WriteLine($"El numero menor al inicio es {menor}");
            numeros.ForEach(n=>{
                if (n < menor)
                {
                    menor = n;
             
                }
        
            });
            Console.WriteLine($"Menor numero --> {menor}");

        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
    }
    
    
    
    
 
    
    
    
    
}
