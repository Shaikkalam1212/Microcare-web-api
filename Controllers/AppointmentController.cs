using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microcore.Data;
using Microcore.Models;
using System;
using System.Threading.Tasks;

namespace Microcore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly TaskAPIDbContext dbcontext;

        public AppointmentsController(TaskAPIDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await dbcontext.Appointments.ToArrayAsync();
            return Ok(appointments);
        }

        
        [HttpPost]
        public async Task<IActionResult> BookAppointment(Appointment appointment)
        {
            var apt = new Appointment()
            {
                Id = Guid.NewGuid(),
                Opno = appointment.Opno,
                Name = appointment.Name,
                Age = appointment.Age,
                Number = appointment.Number,
                Doctor = appointment.Doctor,
                Referal = appointment.Referal,
                Address = appointment.Address,
                AppointmentTime = DateTime.UtcNow
            };

            await dbcontext.Appointments.AddAsync(apt);
            await dbcontext.SaveChangesAsync();
            return Ok(apt);
        }

        
        [HttpGet("{opno}")]
        public async Task<IActionResult> GetAppointmentByOpno([FromRoute] int opno)
        {
            var op = await dbcontext.Appointments
                                    .FirstOrDefaultAsync(a => a.Opno == opno);

            if (op == null)
                return NotFound();

            return Ok(op);
        }

        
        [HttpDelete("{opno}")]
        public async Task<IActionResult> DeleteAppointmentByOpno([FromRoute] int opno)
        {
            var opdt = await dbcontext.Appointments
                                      .FirstOrDefaultAsync(a => a.Opno == opno);

            if (opdt == null)
                return NotFound();

            dbcontext.Appointments.Remove(opdt);
            await dbcontext.SaveChangesAsync();

            return Ok(opdt);
        }
    }
}
