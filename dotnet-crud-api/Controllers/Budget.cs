using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace dotnet_crud_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Budget : ControllerBase
    {
        // GET: api/<Budget>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<Budget>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Budget>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<Budget>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Budget>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
