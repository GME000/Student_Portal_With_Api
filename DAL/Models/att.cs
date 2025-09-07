using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class att
    {
        [Key]
        public int aid { get; set; }

        [Required]
        public DateTime adate { get; set; }

        [Required]
        public bool astatus { get; set; }

        [Required]
        [ForeignKey("student")]
        public int Id { get; set; } 

        public virtual Stu student { get; set; }
    }
}
