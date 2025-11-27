using Microsoft.EntityFrameworkCore;

namespace Microcore.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        public int Opno { get; set; }
        public string PatientName { get; set; }    
        public long Number {get; set; }
        public String Address {  get; set; }
      
    }
}
