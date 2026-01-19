using Simulationticket17.Models.Base;

namespace Simulationticket17.Models
{
    public class Worker : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DesignationId { get; set; }
        public string ImageName { get; set; }
        public Designation Designation { get; set; }
    }
}
