using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository_DI
{
    internal class SqlProductRepository
    {
        public void InsertProduct()
        {
            Console.WriteLine("Inserting product into SQL database...");
        }

        public void FetchProduct()
        {
            Console.WriteLine("Fetching product from SQL database...");
        }
    }
}
