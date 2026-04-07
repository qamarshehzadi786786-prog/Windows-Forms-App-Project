using App.core.Models;
using App.core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.core.Contracts;


namespace App.core.Contracts
{
    public interface IProductService
    {
       Product Add(Product product);
         bool Update(Product product);
        bool Delete(string id);

        Product GetById(string id);

        List<Product> GetAll();

        List<Product> Search(string text, ProductCategoryEnum? Category, ProductStatusEnum? Status);

    }
}
