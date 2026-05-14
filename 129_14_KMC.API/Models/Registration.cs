using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _129_14_KMC.API.Models
{
    [Table("Registrations")] 
    public class Registration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int RegID { get; set; }

        [Required(ErrorMessage = "Event ID is required")]
        public int EventID { get; set; }

        [Required(ErrorMessage = "Participant Name is required")]
        [StringLength(150)] 
        public string ParticipantName { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string ParticipantEmail { get; set; }

        [Phone]
        [StringLength(15)]
        public string ParticipantPhone { get; set; }

        public DateTime RegDate { get; set; } = DateTime.Now;

      
        public virtual Event Event { get; set; }
    }
}