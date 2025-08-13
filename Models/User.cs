using System.ComponentModel.DataAnnotations;

namespace BackendMachineCode.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(25)]
        public string Name { get; set; }

        [Required]
        public string Gender { get; set; } 

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string Email { get; set; }

        [Required]
        public string Mobile { get; set; }

        public string Phone { get; set; }

        [Required]
        public Guid StateId { get; set; }  

        public Guid CityId { get; set; }
        public virtual State State { get; set; }
        public virtual City City { get; set; }
        public List<string>? Hobbies { get; set; } = new List<string>();

        public string? PhotoPath { get; set; }

        public bool AgreeTerms { get; set; }
    }

    public class UserDto
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }
        public string? PhotoPath { get; set; }
        public string Email { get; set; }
    }
    public class insertUserDto
    {
        [Required, MaxLength(25)]
        public string Name { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string Email { get; set; }

        [Required]
        public string Mobile { get; set; }

        public string Phone { get; set; }

        [Required]
        public Guid StateId { get; set; }

        public Guid CityId { get; set; }
        public List<string>? Hobbies { get; set; } = new List<string>();

        public string? PhotoPath { get; set; }

        public bool AgreeTerms { get; set; }
    }
}

