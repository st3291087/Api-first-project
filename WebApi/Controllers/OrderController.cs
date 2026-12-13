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
    public class OrderController : ControllerBase
    {
        IOrderService OrderService;
        IMapper _mapper;
        public OrderController(IOrderService OrderService, IMapper mapper)
        {
            this.OrderService = OrderService;
            this._mapper = mapper;
        }


        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResDTO>> Get(int id)
        {
            Order order = await OrderService.Get(id);
            if (order == null)
                return NotFound();
            return Ok(_mapper.Map<Order, OrderResDTO>(order));

        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<OrderResDTO>> Post([FromBody] OrderReqDTO orderReqDTO)
        {

            Order order = _mapper.Map<OrderReqDTO, Order>(orderReqDTO);

            await OrderService.Post(order);
            OrderResDTO userDTOResponse = _mapper.Map<Order, OrderResDTO>(order);


            return CreatedAtAction(nameof(Get), new { id = userDTOResponse.Id }, userDTOResponse);
        }

        // PUT api/<OrderController>/5
       
    }
}
