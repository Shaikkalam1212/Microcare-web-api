using Microsoft.VisualBasic;

namespace Microcore.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public int Opno { get; set; } 
        public string Name { get; set; }
        public int Age { get; set; }
        public long Number { get; set; }
        
        public string Doctor { get; set; }
        public string Referal {  get; set; }
        public String Address { get; set; }
        public DateTime AppointmentTime { get; set; }
       
       
        
    }
}
