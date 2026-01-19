using Simulationticket17.Models.Base;

namespace Simulationticket17.Models
{
    public class Designation : BaseEntity
    {
        public string Name { get; set; }
        public List<Worker> Workers { get; set; } = new List<Worker>();
    }
}
