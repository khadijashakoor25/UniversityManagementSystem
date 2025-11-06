using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Models
{
    public class Student
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string DepartmentId { get; set; }//fk

        //FK rs
        public virtual Department Department { get; set; } //many -to-one (rs to dept table) - refernce ( a pointer ) to another entity 
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();//one to many (list of all enrollments this student has).

        //implementing Icollection interface( - better than Ienumerable , as it supports both read and write , also allows add , remove , check items in collection
    }
}
