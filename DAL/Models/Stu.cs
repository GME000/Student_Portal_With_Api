using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Stu
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string PName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public float Grade { get; set; }
        [Required]
        public string Address { get; set; }

        public virtual ICollection<att> atten { get; set; } = new List<att>();
        public virtual ICollection<cls> classes { get; set; } = new List<cls>();
    }
}
