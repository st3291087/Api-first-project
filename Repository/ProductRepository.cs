using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    //The assignment asks the product search to page with Skip and Take and return the total count with CountAsync (your commented code was going in that direction)
    public class ProductRepository : IProductRepository
    {
        Project_APIContext _dbContext;
        public ProductRepository(Project_APIContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Product>> Get(string? name,string? desc,int? minPrice,int? maxPrice,int?[] categoryIds)
        {
            return await _dbContext.Products.Where(Product =>
            (desc == null ? (true) : (Product.Description.Contains(desc)))

            && ((name == null) ? (true) : (Product.ProductName.Contains(name)))
            && ((minPrice == null) ? (true) : (Product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (Product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(Product.CategoryId))))
                .OrderBy(Product => Product.Price).ToListAsync();

            //List<Product> products = await query.Skip((positon - 1) * skip)
            //    .Take(skip).Include(product => product.Category).ToListAsync();
            //var total = await query.CountAsync();

            //return (products, total);
        }
        

            
        }
        
    }

