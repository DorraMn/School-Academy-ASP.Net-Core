using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace school.Models
{
    public class Utilisateur
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Username { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password {  get; set; } 
   
    }
}
