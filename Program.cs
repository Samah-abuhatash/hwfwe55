using ConsoleApp2.Data;
using ConsoleApp2.models;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
             ApplicationDbContext context = new ApplicationDbContext();
            var category = new Catgorey
            {
                Name = "Fun Educational Games"
            };

            context.Catgorescs.Add(category); 
            context.SaveChanges(); 

           
            var product = new Product
            {
                Name = "Math Fun Game",
                Description = "A game that helps kids learn math in a fun way",
                Rate = 4.7,
                price = 25.5
            };

            context.proudcts.Add(product);
            context.SaveChanges(); 
            Console.WriteLine("Hello, World!");
        }
    }
}
