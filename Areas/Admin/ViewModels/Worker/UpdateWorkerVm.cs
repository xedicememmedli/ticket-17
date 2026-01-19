using Simulationticket17.Models;

namespace Simulationticket17.Areas.Admin.ViewModels.Worker
{
    public class UpdateWorkerVm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Id { get; set; }
        public int DesignationId { get; set; }
        public IFormFile? ImageFile { get; set; }
        public List<Designation> Designations { get; set; } = new List<Designation>();

    }
}
