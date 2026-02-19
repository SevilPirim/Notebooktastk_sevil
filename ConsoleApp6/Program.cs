using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Notebook menimkmp = new Notebook("Acer Nitro",0,2200,16);


            menimkmp.Sale();
            menimkmp.ShowFullData();
            


        }

        public class Product

        {
            public string name;
            public string description;
            public int count;
            public bool isStock;
            double _price;

            public double Price
            {
                get
                {
                    return _price;
                }
                set 
                {
                    _price = value;
                }
            }


            public void Sale() 
            {
                
                if (this.count > 0)
                {
                    Console.WriteLine("Mehsul var");
                }
                else 
                {
                    Console.WriteLine("Mehsul yoxdur");
                }
            }
        
        }

        public class Notebook : Product
        {
            
            public int storage;
            byte _ram;

            public byte Ram
            {
                get
                {
                    return _ram;
                }
                set
                {
                    _ram = value;
                }
            }

            public Notebook(string name, int count, double price, byte ram)
            {
                this.name = name;
                this.count = count; 
                this.Price = price;
                this.Ram = ram; 
            }



            public string GetFullInfo()
            {
                return $"AD:{name}, SAY:{count}, QIYMET:{Price}, RAM:{Ram}";

            }
            public void ShowFullData()
            {
                Console.WriteLine(GetFullInfo());
            
            }
        }
    
    
    
    
    
    
    
    
    
    
    }
}
