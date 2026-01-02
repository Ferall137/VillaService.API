using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillaService.API.Data;
using VillaService.API.Logging;
using VillaService.API.Models;
using VillaService.API.Models.Dto;

namespace VillaService.API.Controllers
{
    [Route("api/VillaAPI")]
    [ApiController]
    public class VillaAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogging _logger;
        private readonly IMapper _mapper;

        public VillaAPIController(ApplicationDbContext db, ILogging logger, IMapper mapper)
        {
            _db = db;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<VillaDTO>>> GetVillas()
        {
            var villas = await _db.Villas.ToListAsync();
            var villaDTOs = _mapper.Map<List<VillaDTO>>(villas);
            return Ok(villaDTOs);
        }

        [HttpGet("{id:int}", Name = "GetVilla")]
        [ProducesResponseType(StatusCodes.Status200OK)]  
        [ProducesResponseType(StatusCodes.Status400BadRequest)]  
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        //[ProducesResponseType(200, Type = typeof(VillaDTO))]
        public async Task<ActionResult<VillaDTO>> GetVilla(int id)
        {
            _logger.Log($"Запрос виллы с Id = {id}", "info");

            if (id == 0)
            {
                return BadRequest();
            }
            var villa = await _db.Villas.FirstOrDefaultAsync(u => u.Id == id);
            if (villa == null)
            {
                _logger.Log($"Villa с Id = {id} не найдена", "error");
                return NotFound();
            }
            _logger.Log($"Villa с Id = {id} успешно получена", "info");
            return Ok(_mapper.Map<VillaDTO>(villa));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task <ActionResult<VillaDTO>> CreateVilla([FromBody] VillaCreateDTO villaDTO) // Создание
        {
            _logger.Log($"Попытка создать виллу: {villaDTO?.Name}", "info");
            if (villaDTO == null)
            {
                _logger.Log("Ошибка: получен пустой объект для создания", "error");
                return BadRequest();
            }    
               
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _db.Villas.AnyAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower()))
            {
                _logger.Log($"Ошибка: Villa {villaDTO.Name} уже существует", "error");
                ModelState.AddModelError("CustomError", "Villa already exists!");
                return BadRequest(ModelState);
            }

            var model = _mapper.Map<Villa>(villaDTO);
            model.CreatedDate = DateTime.Now;

            await _db.Villas.AddAsync(model);
            await _db.SaveChangesAsync();

            _logger.Log($"Villa {villaDTO.Name} успешно создана с Id = {model.Id}", "info");

            return CreatedAtRoute("GetVilla", new { id = model.Id }, _mapper.Map<VillaDTO>(model));
        }


        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id:int}", Name = "DeleteVilla")]
        [Authorize(Roles = "Admin")]
        public async Task <IActionResult> DeleteVilla(int id)
        {
            _logger.Log($"Попытка удалить виллу Id = {id}", "info");

            if (id == 0)
            {
                return BadRequest();
            }    
            var villa =  await _db.Villas.FirstOrDefaultAsync(u => u.Id == id);
            if (villa == null)
            {
                _logger.Log($"Ошибка: Villa с Id = {id} не найдена", "error");
                return NotFound();
            }
            _db.Villas.Remove(villa);
            await _db.SaveChangesAsync();
            _logger.Log($"Villa Id = {id} успешно удалена", "info");
            return NoContent();
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task <IActionResult> UpdateVilla(int id, [FromBody] VillaUpdateDTO villaDTO)
        {
            _logger.Log($"Попытка обновить виллу Id = {id}", "info");

            if (villaDTO == null || id != villaDTO.Id)
            {
                return BadRequest();
            }
              
            var villaFromDb = await _db.Villas.FirstOrDefaultAsync(v => v.Id == id);
            if (villaFromDb == null)
            {
                _logger.Log($"Ошибка: Villa с Id = {id} не найдена", "error");
                return NotFound();
            }

            _mapper.Map(villaDTO, villaFromDb);

            await _db.SaveChangesAsync();
            _logger.Log($"Villa Id = {id} успешно обновлена", "info");
            return NoContent();
        }

        [HttpPatch("{id:int}", Name = "UpdatePartialVilla")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task <IActionResult> UpdatePartialVilla(int id, [FromBody] JsonPatchDocument<VillaUpdateDTO> patchDTO)
        {
            _logger.Log($"Попытка частичного обновления виллы Id = {id}", "info");

            if (patchDTO == null || id <= 0)
            {
                return BadRequest();
            }

            var villaFromDb = await _db.Villas.FirstOrDefaultAsync(v => v.Id == id);
            if (villaFromDb == null)
            {
                _logger.Log($"Ошибка: Villa с Id = {id} не найдена", "error");
                return NotFound();
            }

            var villaDTO = _mapper.Map<VillaUpdateDTO>(villaFromDb);

            patchDTO.ApplyTo(villaDTO, ModelState);
            if (!ModelState.IsValid)
            {
                _logger.Log($"Ошибка при применении patch: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)))}", "error");
                return BadRequest(ModelState);
            }
            _mapper.Map(villaDTO, villaFromDb);
            await _db.SaveChangesAsync();
            _logger.Log($"Villa Id = {id} успешно частично обновлена", "info");
            return NoContent();
        }
    }
}
