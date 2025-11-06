using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Models
{
    public class Enrollment
    {

        public int Id { get; set; }
        public string StudentId { get; set; } //fk
        public int CourseId { get; set; }//fk
        public decimal? Grade { get; set; } // nullable grade- represnt missing ones

        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }

        //( a bridge table  connecting students and course s - many to many rs)
    }
}
