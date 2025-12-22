using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using WebApiAdvance.DAL.EFCore;
using WebApiAdvance.Entities;
using WebApiAdvance.Entities.DTOs.CategoryDtos;
using WebApiAdvance.Entities.DTOs.ProductDtos;

namespace WebApiAdvance.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
		private readonly ApiDbContext _context;
		public CategoriesController(ApiDbContext context)
		{
			_context = context;
		}

		[HttpGet]

		public async Task<IActionResult> GetAllCategories()
		{
			var categories = await _context.Categories.ToListAsync();
			return StatusCode((int)HttpStatusCode.OK, categories);
		}

		[HttpGet]

		public async Task<IActionResult> GetProductById(Guid id)
		{
			Category category = await _context.Categories.FirstOrDefaultAsync(x => x.Id==id);
			if (category == null)
			{
				return NotFound();
			}
			return StatusCode((int)HttpStatusCode.OK, category);
		}

		[HttpPost]
		public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
		{
			{
				Category category = new Category
				{
					Name = dto.Name,
					Description = dto.Description,
					CreatedTime = DateTime.UtcNow
				};
				await _context.Categories.AddAsync(category);
				await _context.SaveChangesAsync();
				return NoContent();
			}
		}

		[HttpPut]
		public async Task<IActionResult> UpdateCategory(Guid id, UpdateCategoryDto dto)
		{
			Category validcategory = await _context.Categories.FirstOrDefaultAsync(t => t.Id == id);
			if (validcategory == null)
			{
				return NotFound("Tapilmadi");
			}
			validcategory.Name = dto.Name==null ? validcategory.Name : dto.Name;
			validcategory.Description = dto.Description==null ? validcategory.Description : dto.Description;
			validcategory.UpdatedTime = DateTime.UtcNow;
			_context.Categories.Update(validcategory);
			await _context.SaveChangesAsync();
			return Ok();
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteCategory(Guid id)
		{
			Category validcategory = await _context.Categories.FirstOrDefaultAsync(t => t.Id == id);
			if (validcategory==null)
			{
				return NotFound();
			}
			_context.Categories.Remove(validcategory);
			await _context.SaveChangesAsync();
			return Ok("Deleted");
		}
	}
}
