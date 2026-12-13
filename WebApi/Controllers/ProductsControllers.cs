using AutoMapper;
using DTO;
using Entity;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    
    [ApiController]
    
    public class ProductsControllers : ControllerBase
    {
        IProductService productService;
        IMapper _mapper;
        public ProductsControllers(IProductService productService, IMapper mapper)
        {
            this.productService = productService;
            this._mapper = mapper;
        }
        // GET: api/<ProductsControllers>
        [HttpGet]


        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get(string? name, string? desc, int? minPrice, int? maxPrice,[FromQuery] int?[] categoryIds)
        {

            IEnumerable<Product> products = await productService.Get(name, desc, minPrice, maxPrice, categoryIds);
            IEnumerable<ProductDTO> ProductDTO = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTO>>(products);


            return products == null ? NoContent() : Ok(ProductDTO);

        }

        
    }
}
