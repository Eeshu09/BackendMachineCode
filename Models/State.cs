using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Text.Json.Serialization;

namespace BackendMachineCode.Models
{
    public class State
    {
        //[Key]
        //public Guid Id { get; set; }
        //public string Name { get; set; }
        //public ICollection<City> Cities { get; set; } = new List<City>();

        public Guid Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public virtual ISet<City>? City { get; set; }

    }
    public class StateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<CityDto> Cities { get; set; }
    }
}
