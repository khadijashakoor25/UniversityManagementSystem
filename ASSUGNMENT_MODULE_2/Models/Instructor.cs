using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Models
{
    public class Instructor
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
        // one intstructor can manage many depts
    }
}
