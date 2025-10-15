using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Stock_Management_WEB_API_Code_First_Ass_7.Models;
using Stock_Management_WEB_API_Code_First_Ass_7.Repositry;

namespace Stock_Management_WEB_API_Code_First_Ass_7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralController : ControllerBase
    {
        private readonly IPeripheralRepository _repo;

        public PeripheralController(IPeripheralRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetAllPeripheralsAsync()
        {
            var list=await _repo.GetAllPeripheralsAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Peripheral>> GetPeripheralByIdAsync(int id)
        {
            var p=await _repo.GetPeripheralByIdAsync(id);
            return Ok(p);
        }

        [HttpPost]
        public async Task<ActionResult> AddPeripheralAsync(Peripheral p)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _repo.AddPeripheralAsync(p);
            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> DeletPeripheralAsync(int id)
        {
            await _repo.DeletePeripheralAsync(id);
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> UpdatePeripheralAsync(Peripheral p)
        {
            await _repo.UpdatePeripheralAsync(p);
            return Ok();
        }
    }
}
