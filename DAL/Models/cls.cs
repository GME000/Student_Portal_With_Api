using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class cls
    {
        [Key]
        public int cid { get; set; }

        [Required]
        public string cname { get; set; }

        [Required]
        [ForeignKey("student")]
        public int Id { get; set; } 

        public virtual Stu student { get; set; }
    }
}
