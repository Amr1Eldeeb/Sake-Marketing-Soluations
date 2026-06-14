using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sake_Marketing_Soluations.Date;
using Sake_Marketing_Soluations.Models;
using System;

namespace Sake_Marketing_Soluations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _context.Employees.ToListAsync();
            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

            foreach (var employee in employees)
            {
                employee.ImageUrl = $"{baseUrl}/{employee.ImageUrl}";
            }

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            employee.ImageUrl = $"{baseUrl}/{employee.ImageUrl}";

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] string fullName, [FromForm] string subTitle, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("Image is required.");

            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            }

            var uploadsFolder = Path.Combine(webRootPath, "images", "employees");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            var employee = new Employee
            {
                FullName = fullName,
                SubTitle = subTitle,
                ImageUrl = $"images/employees/{uniqueFileName}"
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            employee.ImageUrl = $"{baseUrl}/{employee.ImageUrl}";

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] string fullName, [FromForm] string subTitle, IFormFile? image)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            employee.FullName = fullName;
            employee.SubTitle = subTitle;

            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            }

            if (image != null && image.Length > 0)
            {
                var oldImagePath = Path.Combine(webRootPath, employee.ImageUrl);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }

                var uploadsFolder = Path.Combine(webRootPath, "images", "employees");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                employee.ImageUrl = $"images/employees/{uniqueFileName}";
            }

            await _context.SaveChangesAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            employee.ImageUrl = $"{baseUrl}/{employee.ImageUrl}";

            return Ok(employee);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            }

            var imagePath = Path.Combine(webRootPath, employee.ImageUrl);
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Deleted successfully" });
        }
    }
}
