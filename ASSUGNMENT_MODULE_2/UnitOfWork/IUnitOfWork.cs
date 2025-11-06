using ASSUGNMENT_MODULE_2.Models;
using ASSUGNMENT_MODULE_2.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {

        IRepository<Student> Students { get; }
        IRepository<Course> Courses { get; }
        IRepository<Instructor> Instructors { get; }
        IRepository<Department> Departments { get; }
        IRepository<Enrollment> Enrollments { get; }

        int SaveChanges();


    }
}
