using Microsoft.AspNetCore.Mvc.ActionConstraints;
using static System.Reflection.Metadata.BlobBuilder;

namespace ITISystem.Models
{
    public class InstructorBL
    {
        private List<Instructor> listIns;

        public InstructorBL()
        {
            
        }

        public List<Instructor> getAll()
        {
            return listIns;
        }

        public Instructor getById(Guid id)
        {
            return listIns.FirstOrDefault(b => b.InstructorId == id);
        }
    }
}
