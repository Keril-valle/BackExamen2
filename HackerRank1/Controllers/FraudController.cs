using LibraryService.WebAPI.DTOs;
using LibraryService.WebAPI.Data;
using LibraryService.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraudController : ControllerBase
    {
        private readonly IFraudService _fraudService;

        public FraudController(IFraudService fraudService)
        {
            _fraudService = fraudService;
        }

        // GET: api/fraud
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var frauds = await _fraudService.GetAllAsync();
            return Ok(frauds);
        }

        // POST: api/fraud
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFraudDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ImpostorDetails))
            {
                return BadRequest(new { message = "El campo ImpostorDetails es obligatorio." });
            }

            var fraud = new Fraud
            {
                ImpostorDetails = dto.ImpostorDetails,
                ContactInfo = dto.ContactInfo ?? string.Empty,
                Comments = dto.Comments ?? string.Empty
            };

            var created = await _fraudService.CreateAsync(fraud);

            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
    }
}
