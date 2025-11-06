using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASSUGNMENT_MODULE_2.Data;
using ASSUGNMENT_MODULE_2.Models;
using ASSUGNMENT_MODULE_2.Repositories;
using ASSUGNMENT_MODULE_2.UnitOfWork;

namespace ASSUGNMENT_MODULE_2.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContext _context;

        private IRepository<Student> _students;
        private IRepository<Course> _courses;
        private IRepository<Instructor> _instructors;
        private IRepository<Department> _departments;
        private IRepository<Enrollment> _enrollments;

        public UnitOfWork(DataContext context)
        {
            _context = context;
        }

        public IRepository<Student> Students => _students ?? (_students = new Repository<Student>(_context));
        public IRepository<Course> Courses => _courses ?? (_courses = new Repository<Course>(_context));
        public IRepository<Instructor> Instructors => _instructors ?? (_instructors = new Repository<Instructor>(_context));
        public IRepository<Department> Departments => _departments ?? (_departments = new Repository<Department>(_context));
        public IRepository<Enrollment> Enrollments => _enrollments ?? (_enrollments = new Repository<Enrollment>(_context));

        IRepository<Student> IUnitOfWork.Students => throw new NotImplementedException();

        IRepository<Course> IUnitOfWork.Courses => throw new NotImplementedException();

        IRepository<Instructor> IUnitOfWork.Instructors => throw new NotImplementedException();

        IRepository<Department> IUnitOfWork.Departments => throw new NotImplementedException();

        IRepository<Enrollment> IUnitOfWork.Enrollments => throw new NotImplementedException();

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }




    }
}
