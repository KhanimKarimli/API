using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using WebApiAdvance.DAL.EFCore;
using WebApiAdvance.Entities;
using WebApiAdvance.Entities.DTOs.ProductDtos;

namespace WebApiAdvance.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class ProductsController : ControllerBase
	{
		private readonly ApiDbContext _context;
		public ProductsController(ApiDbContext context)
		{
			_context = context;
		}

		[HttpGet]

		public async Task<IActionResult> GetAllProducts()
		{
			var products = await _context.Products.ToListAsync();
			return StatusCode((int)HttpStatusCode.OK, products);
		}

		[HttpGet]

		public async Task<IActionResult> GetProductById(Guid id)
		{
			Product product = await _context.Products.FirstOrDefaultAsync(x => x.Id==id);
			if (product == null)
			{
				return NotFound();
			}
			return StatusCode((int)HttpStatusCode.OK, product);
		}

		[HttpPost]
		public async Task<IActionResult> CreateProduct(CreateProductDto dto)
		{
			{
				Product product = new Product
				{
					Name = dto.Name,
					Description = dto.Description,
					Price = dto.Price,
					Count=dto.Count,
					CategoryId=dto.CategoryId,
					CreatedTime = DateTime.UtcNow
				};
				await _context.Products.AddAsync(product);
				await _context.SaveChangesAsync();
				return NoContent();
			}
		}

		[HttpPut]
		public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductDto dto)
		{
			Product validproduct = await _context.Products.FirstOrDefaultAsync(t => t.Id == id);
			if (validproduct == null)
			{
				return NotFound("Tapilmadi");
			}
			validproduct.Name = dto.Name==null ? validproduct.Name : dto.Name;
			validproduct.Description = dto.Description==null ? validproduct.Description : dto.Description;
			validproduct.Price = dto.Price==null ? validproduct.Price : dto.Price;
			validproduct.Count = dto.Count==null ? validproduct.Count : dto.Count;
			validproduct.CategoryId = dto.CategoryId==null ? validproduct.CategoryId : dto.CategoryId;
			validproduct.UpdatedTime = DateTime.UtcNow;
			_context.Products.Update(validproduct);
			await _context.SaveChangesAsync();
			return Ok();
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteProduct(Guid id)
		{
			Product validproduct = await _context.Products.FirstOrDefaultAsync(t => t.Id == id);
			if (validproduct==null)
			{
				return NotFound();
			}
			_context.Products.Remove(validproduct);
			await _context.SaveChangesAsync();
			return Ok("Deleted");
		}
	}
}

