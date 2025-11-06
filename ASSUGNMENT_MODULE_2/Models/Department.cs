using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Models
{
    public class Department
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public int HeadInstructorId { get; set; }
        public virtual Instructor Head { get; set; } // each dept has-a head instr

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>(); // dept has many courses(one to many)
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();// dept has many students (one to many)
    }
}
