using Microsoft.AspNetCore.Mvc;
using FlashmobServiceWebAPI.Models;
using FlashmobServiceWebAPI.Data;

namespace FlashmobServiceWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly DataContext _context;

        public CategoriesController(DataContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public IActionResult GetCategories()
        {
            return Ok(_context.Categories);
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public IActionResult GetCategory(string id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound($"Категорію з ID {id} не знайдено");

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest("Назва категорії обов'язкова");

            _context.Categories.Add(category);

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(string id, Category updatedCategory)
        {
            var existingCategory = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (existingCategory == null)
                return NotFound($"Категорію з ID {id} не знайдено");

            if (string.IsNullOrWhiteSpace(updatedCategory.Name))
                return BadRequest("Назва категорії обов'язкова");

            existingCategory.Name = updatedCategory.Name;
            existingCategory.Description = updatedCategory.Description;

            return Ok(existingCategory);
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(string id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound($"Категорію з ID {id} не знайдено");

            // Перевірка чи категорія використовується у флешмобах
            if (_context.Flashmobs.Any(f => f.CategoryId == id))
                return BadRequest("Неможливо видалити категорію, яка використовується у флешмобах");

            _context.Categories.Remove(category);
            return NoContent();
        }
    }
}