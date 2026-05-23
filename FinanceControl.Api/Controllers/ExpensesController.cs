using FinanceControl.Application.DTOs.Expense;
using FinanceControl.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _service;
        public ExpensesController(IExpenseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] Guid? categoryId, [FromQuery] int? expenseType, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            if (page.HasValue || pageSize.HasValue || categoryId.HasValue || expenseType.HasValue || from.HasValue || to.HasValue)
            {
                var paging = new FinanceControl.Application.Common.PagingParams { Page = page ?? 1, PageSize = pageSize ?? 20 };
                var filter = new FinanceControl.Application.DTOs.Expense.ExpenseFilterDto { CategoryId = categoryId, ExpenseType = expenseType.HasValue ? (FinanceControl.Domain.Enums.ExpenseType?)expenseType.Value : null, DateFrom = from, DateTo = to };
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
        public async Task<IActionResult> Create([FromBody] CreateUpdateExpenseDto model)
        {
            var dto = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateUpdateExpenseDto model)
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
