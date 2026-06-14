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
    public class ServicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ServicesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. GET: api/Services
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var services = await _context.Services.ToListAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

            foreach (var service in services)
            {
                service.ImageUrl = $"{baseUrl}/{service.ImageUrl}";
            }

            return Ok(services);
        }

        // 2. GET: api/Services/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

            service.ImageUrl = $"{baseUrl}/{service.ImageUrl}";

            return Ok(service);
        }

        // 3. POST: api/Services
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] string name, [FromForm] string description, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("Required");

            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            }

            var uploadsFolder = Path.Combine(webRootPath, "images", "services");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            var service = new Service
            {
                Name = name,
                Description = description,
                ImageUrl = $"images/services/{uniqueFileName}"
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync(); 

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            service.ImageUrl = $"{baseUrl}/{service.ImageUrl}";

            return Ok(service);
        }

        // 4. PUT: api/Services/5 (تعديل)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] string name, [FromForm] string description, IFormFile? image)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            service.Name = name;
            service.Description = description;

            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            }

            if (image != null && image.Length > 0)
            {
                var oldImagePath = Path.Combine(webRootPath, service.ImageUrl);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }

                var uploadsFolder = Path.Combine(webRootPath, "images", "services");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                service.ImageUrl = $"images/services/{uniqueFileName}";
            }

            await _context.SaveChangesAsync(); 

            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            service.ImageUrl = $"{baseUrl}/{service.ImageUrl}";

            return Ok(service);
        }

        // 5. DELETE: api/Services/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            var imagePath = Path.Combine(_env.WebRootPath, service.ImageUrl);
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Deleted Successfuly" });
        }
    }
}
