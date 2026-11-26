using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCFirstApplication.Models.Entity
{
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        
        [MaxLength(100)]
        public String name { get; set; }
        
        [MaxLength(100)]
        public String EmailAddress { get; set;}

        [MaxLength(50)]
        public String password {get; set;}
        
        [MaxLength(100)]
        public String? BioData { get; set; }
        public char Gender { get; set; }
    }
}
