using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class CrsResult
    {
        public Guid CrsResultId { get; set; }
        public int Degree { get; set; }

        
        public Guid? CourseId { get; set; }
        public virtual Course Course { get; set; }

        
        public Guid? TraineeId { get; set; }
        public virtual Trainee Trainee { get; set; }
    }
}
