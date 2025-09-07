using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class StuDto
    {
        public int Id { get; set; } 
        public string Name { get; set; } 
        public string PName { get; set; } 
        public int Age { get; set; } 
        public float Grade { get; set; } 
        public string Address { get; set; } 
        public ICollection<attDto> Atten { get; set; } = new List<attDto>(); 
        public ICollection<clsDto> Classes { get; set; } = new List<clsDto>(); 
    }
}
