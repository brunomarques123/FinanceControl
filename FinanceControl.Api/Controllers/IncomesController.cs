using FinanceControl.Application.DTOs.Income;
using FinanceControl.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IncomesController : ControllerBase
    {
        private readonly IIncomeService _service;
        public IncomesController(IIncomeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] Guid? accountId)
        {
            if (page.HasValue || pageSize.HasValue || from.HasValue || to.HasValue || accountId.HasValue)
            {
                var paging = new FinanceControl.Application.Common.PagingParams { Page = page ?? 1, PageSize = pageSize ?? 20 };
                var filter = new FinanceControl.Application.DTOs.Income.IncomeFilterDto { DateFrom = from, DateTo = to, AccountId = accountId };
                var result = await _service.GetPagedAsync(paging, filter);
                return Ok(result);
            }
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUpdateIncomeDto model)
        {
            var dto = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateUpdateIncomeDto model)
        {
            var updated = await _service.UpdateAsync(id, model);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
