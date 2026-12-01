using AutoMapper;
using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        ICategoryService categoryService;
        IMapper _mapper;
        public CategoryController(ICategoryService CategoryService, IMapper mapper)
        {
            this.categoryService = CategoryService;
            this._mapper = mapper;

        }
        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
          
            IEnumerable<Category> category = await categoryService.Get();

            if (category != null)
            {
                //In C#, local variables are written in camelCase: categoryDTO
                IEnumerable<CategoryDTO> CategoryDTO = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(category);

                return Ok(CategoryDTO);
            }
            else return NotFound();
        }


        // POST api/<CategoryController>
      
    }
}
