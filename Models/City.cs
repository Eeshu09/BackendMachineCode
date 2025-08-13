using System.ComponentModel.DataAnnotations;

namespace BackendMachineCode.Models
{
    public class City
    {
        //[Key]
        //public Guid Id { get; set; }
        //public string Name { get; set; }

        //public Guid StateId { get; set; }
        //public State State { get; set; }
        public Guid Id { get; set; }
        public Guid StateId { get; set; }
        public virtual State? State { get; set; }
        public string Name { get; set; }
    }
    public class CityDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
