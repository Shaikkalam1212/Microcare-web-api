using Microcore.Data;
using Microcore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Microcore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : Controller
    {
        private readonly TaskAPIDbContext taskAPIDb;

        public PatientController(TaskAPIDbContext taskAPIDb)
        {
            this.taskAPIDb = taskAPIDb;
        }
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var pts = await taskAPIDb.Patients.ToListAsync();
            return Ok(pts);
        }
        [HttpGet]
        [Route("{Opno}")]
        public async Task<IActionResult> FindByFileno(int Opno)
        {
            var patient = await taskAPIDb.Patients
                                .FirstOrDefaultAsync(p => p.Opno == Opno); ;
                if(patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }

        [HttpDelete]
        [Route("{Opno}")]
        public async Task<IActionResult> DeletePatient(int Opno)
        {
            
            var del = await taskAPIDb.Patients
                                     .FirstOrDefaultAsync(p => p.Opno == Opno);

            if (del == null)
            {
                return NotFound(); 
            }

            taskAPIDb.Patients.Remove(del);
            await taskAPIDb.SaveChangesAsync();

            return NoContent(); 
        }
    
     

    }
}