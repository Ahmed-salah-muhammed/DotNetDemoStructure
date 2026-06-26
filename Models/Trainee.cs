using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Trainee
    {
        public Guid TraineeId { get; set; }
        public string Name { get; set; }
        public string Grade { get; set; }
        public string Address { get; set; }
        public string ImageURl { get; set; }

        public Guid? DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        public virtual CrsResult CrsResult { get; set; }
    }

}
