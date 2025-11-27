using Microcore.Data;
using Microcore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Microcore.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class GetallDoctors : Controller
    {
        private readonly TaskAPIDbContext dbContext;

        public GetallDoctors(TaskAPIDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doc = await dbContext.Doctors.ToListAsync();
            return Ok(doc);
        }
        [HttpPost]
        public async Task<IActionResult>AddDoctors(doctor Doct)
        {
            var Doc = new doctor()
            {
                DoctorId = Doct.DoctorId,
                Name = Doct.Name,
                Specialization = Doct.Specialization,
            };
            await dbContext.Doctors.AddAsync(Doc);
            await dbContext.SaveChangesAsync();
            return Ok(Doc);
        }

    }
}
