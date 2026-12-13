using AutoMapper;
using DTO;
using Entity;
using Entity.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Service;
using System.Collections;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class UsersController : ControllerBase
    {
        // GET: api/<UsersController>
        IUserService userService;
        IPassService passService;
        IConfiguration configuration;
        IMapper _mapper;
        private readonly ILogger<UsersController> logger;
        public UsersController(IUserService userService, IConfiguration configuration, ILogger<UsersController> logger,IPassService passService,IMapper mapper)
        {
            this.userService = userService;
            this.passService = passService;
            this.configuration = configuration;
            this.logger = logger;
            this._mapper= mapper;
            logger.LogInformation("user enter");
        }
       

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTOResponse>>> Get()
        {
            IEnumerable<User> user = await userService.Get();

            if (user != null)
            {
                IEnumerable<UserDTOResponse> userDTOResponse = _mapper.Map<IEnumerable<User>, IEnumerable<UserDTOResponse>>(user);

                return Ok(userDTOResponse);
            }
            else return NotFound();
        }
    

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {

            User user= await userService.Get(id);
            UserDTOResponse userDTOResponse=_mapper.Map<User,UserDTOResponse>(user);
                    if (user!=null)
                        return Ok(userDTOResponse);
            else return NotFound();
     
           
        }

    
        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserDTORequest>> Post([FromBody] UserDTORequest userDTORequest)
        {
            logger.LogInformation($"new user singing-\n his name: {userDTORequest.FirstName} {userDTORequest.LastName}, his email: {userDTORequest.Email}");
            int StrengthOfPassword = passService.Post(userDTORequest.Password);
            if (StrengthOfPassword < configuration.GetValue<int>("PasswordString", 3))
                return BadRequest("not a strong password");
       
            User user = _mapper.Map<UserDTORequest, User>(userDTORequest);
            User createdUser = await userService.Post(user);
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(createdUser);



            return CreatedAtAction(nameof(Get), new {id= userDTOResponse.id}, userDTOResponse);
        }

        [HttpPost("login")]
        public async Task<ActionResult<User>> Post([FromBody] UserloginDTO UserloginDTO)
        {
            User user =await userService.Post(UserloginDTO);
            UserDTOResponse UserDTOResponse=_mapper.Map<User, UserDTOResponse>(user);
            if (user != null)
                return Ok(UserDTOResponse);
            else return NotFound();
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserDTORequest userToUpdate)
        {

            int strenghOfPassword = passService.Post(userToUpdate.Password);
            if (strenghOfPassword < 3)
                return BadRequest();
            User user = _mapper.Map<UserDTORequest, User>(userToUpdate);

            await userService.Put(id, user);
            return Ok();
        }

   
        

    }
}
