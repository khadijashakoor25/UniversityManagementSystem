using ASSUGNMENT_MODULE_2;
using ASSUGNMENT_MODULE_2.Data;
using ASSUGNMENT_MODULE_2.Models;
using ASSUGNMENT_MODULE_2.UnitOfWork;
using ASSUGNMENT_MODULE_2.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace ASSUGNMENT_MODULE_2
{
    //{
    //    public interface IEntity
    //    {
    //        int Id { get; set; }
    //    }

    //    public class Student : IEntity
    //    {
    //        public int Id { get; set; }
    //        public string Name { get; set; }
    //        public string DepartmentId { get; set; }


    //        public virtual Department Department { get; set; }
    //        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    //    }

    //    public class Course : IEntity
    //    {
    //        public int Id { get; set; }
    //        public string Title { get; set; }
    //        public int Credits { get; set; }

    //        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    //        public int DepartmentId { get; set; }
    //        public virtual Department Department { get; set; }


    //    }

    //    public class Instructor : IEntity
    //    {
    //        public int Id { get; set; }
    //        public string Name { get; set; }
    //        public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    //    }

    //    public class Department : IEntity
    //    {
    //        public int Id { get; set; }
    //        public string Name { get; set; }

    //        public int HeadInstructorId { get; set; }
    //        public virtual Instructor Head { get; set; }

    //        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    //        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    //    }

    //    public class Enrollment : IEntity
    //    {
    //        public int Id { get; set; }
    //        public string StudentId { get; set; }
    //        public int CourseId { get; set; }
    //        public decimal? Grade { get; set; }

    //        public virtual Student Student { get; set; }
    //        public virtual Course Course { get; set; }

    //    }

    //    //EF codefirst dbcontext 
    //    public class DataContext : DbContext
    //    {
    //        public DataContext() : base("name = ASSUGNMENT_MODULE_2")
    //        {
    //            Database.SetInitializer(new CreateDatabaseIfNotExists<DataContext>());
    //        }

    //        public DbSet<Student> Students { get; set; }
    //        public DbSet<Course> Courses { get; set; }
    //        public DbSet<Instructor> Instructors { get; set; }
    //        public DbSet<Department> Departments { get; set; }
    //        public DbSet<Enrollment> Enrollments { get; set; }

    //        protected override void OnModelCreating(DbModelBuilder modelBuilder)
    //        {
    //            base.OnModelCreating(modelBuilder);
    //            // Instrutor has many departments ?
    //            modelBuilder.Entity<Instructor>().HasMany(i => i.Departments).WithOptional(d => d.Head);
    //        }
    //    }

    //    public interface IRepository<T> where T : class, IEntity
    //    {
    //        IQueryable<T> GetAll();
    //        T GetById(int id);
    //        IQueryable<T> Find(Expression<Func<T, bool>> predicate);

    //        void Add(T entity);
    //        void Update(T entity);
    //        void Delete(T entity);

    //    }

    //    public abstract class RepositoryBase<T> : IRepository<T> where T : class, IEntity
    //    {
    //        protected readonly DataContext _context;
    //        protected readonly DbSet<T> _dbSet;
    //        protected RepositoryBase(DataContext context)
    //        {
    //            _context = context;
    //            _dbSet = context.Set<T>();
    //        }

    //        public virtual IQueryable<T> GetAll()
    //        {
    //            return _dbSet;
    //        }

    //        public virtual T GetById(int id)
    //        {
    //            return _dbSet.Find(id);

    //        }
    //        public virtual IQueryable<T> Find(Expression<Func<T, bool>> predicate)
    //        {
    //            return _dbSet.Where(predicate);
    //        }
    //        public virtual void Add(T entity)
    //        {
    //            _dbSet.Add(entity);
    //        }
    //        public virtual void Update(T entity)
    //        {
    //            var attached = _context.Entry(entity);
    //            if (attached.State == EntityState.Detached)
    //            {
    //                _dbSet.Attach(entity);
    //            }
    //            attached.State = EntityState.Modified;
    //        }

    //        public virtual void Delete(T entity)
    //        {
    //            if (_context.Entry(entity).State == EntityState.Detached)
    //            {
    //                _dbSet.Attach(entity);
    //            }
    //            _dbSet.Remove(entity);
    //        }

    //    }
    //    public class Repository<T> : RepositoryBase<T> where T : class, IEntity
    //    {
    //        public Repository(DataContext context) : base(context) { }
    //    }

    //    public interface IUnitOfWork : IDisposable
    //    {

    //        IRepository<Student> Students { get; }
    //        IRepository<Course> Courses { get; }
    //        IRepository<Instructor> Instructors { get; }
    //        IRepository<Department> Departments { get; }
    //        IRepository<Enrollment> Enrollments { get; }

    //        int SaveChanges();
    //    }
    //    public class UnitOfWork : IUnitOfWork
    //    {
    //        private readonly DataContext _context;

    //        private IRepository<Student> _students;
    //        private IRepository<Course> _courses;
    //        private IRepository<Instructor> _instructors;
    //        private IRepository<Department> _departments;
    //        private IRepository<Enrollment> _enrollments;

    //        public UnitOfWork(DataContext context)
    //        {
    //            _context = context;
    //        }

    //        public IRepository<Student> Students => _students ?? (_students = new Repository<Student>(_context));
    //        public IRepository<Course> Courses => _courses ?? (_courses = new Repository<Course>(_context));
    //        public IRepository<Instructor> Instructors => _instructors ?? (_instructors = new Repository<Instructor>(_context));
    //        public IRepository<Department> Departments => _departments ?? (_departments = new Repository<Department>(_context));
    //        public IRepository<Enrollment> Enrollments => _enrollments ?? (_enrollments = new Repository<Enrollment>(_context));

    //        public int SaveChanges()
    //        {
    //            return _context.SaveChanges();
    //        }

    //        public void Dispose()
    //        {
    //            _context.Dispose();
    //        }




    //    }


}


public class Program
{
    static void Main(string[] args)
    {

        using (var uow = new UnitOfWork(new DataContext()))
        {
            // Create instructor, department, courses, students
            var instr = new Instructor { Name = "Dr. Alice" };
            uow.Instructors.Add(instr);

            var dept = new Department { Name = "Computer Science", Head = instr };
            uow.Departments.Add(dept);

            var course1 = new Course { Title = "Algorithms", Credits = 3, Department = dept };
            var course2 = new Course { Title = "Databases", Credits = 3, Department = dept };
            uow.Courses.Add(course1);
            uow.Courses.Add(course2);

            var student1 = new Student { Name = "Khadija", Department = dept };
            var student2 = new Student { Name = "Ahmed", Department = dept };
            uow.Students.Add(student1);
            uow.Students.Add(student2);


            // Save so EF assigns Ids
            uow.SaveChanges();

            try
            {
                var en1 = new Enrollment { StudentId = student1.Id.ToString(), Course = course1, Grade = 3.7m };
                var en2 = new Enrollment { StudentId = student1.Id.ToString(), Course = course2, Grade = 3.4m };
                var en3 = new Enrollment { StudentId = student2.Id.ToString(), Course = course1, Grade = 2.9m };

                uow.Enrollments.Add(en2);
                uow.Enrollments.Add(en3);

                uow.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION while adding enrollments / saving:");
                Console.WriteLine(ex.GetType().FullName + ": " + ex.Message);
                Console.WriteLine("STACKTRACE:");
                Console.WriteLine(ex.StackTrace ?? "(no stacktrace)");

                //// Print nested inner exceptions (Entity Framework often nests SQL exceptions)
                //var inner = ex.InnerException;
                //while (inner != null)
                //{
                //    Console.WriteLine("INNER: " + inner.GetType().FullName + ": " + inner.Message);
                //    Console.WriteLine(inner.StackTrace ?? "(no stacktrace)");
                //    inner = inner.InnerException;
                //}

                //// Re-throw if you want to stop execution (or comment out to continue)
                //// throw;
            }
          
            var allStudents = uow.Students.GetAll().ToList();
            Console.WriteLine("All students:");
            foreach (var s in allStudents) Console.WriteLine($" - {s.Id}: {s.Name}");

            // Students in CS dept — both Dept.Id and Student.DepartmentId must be int
            var csStudents = uow.Students
                                .Find(s => s.DepartmentId == dept.Id.ToString())
                                .OrderBy(s => s.Name)
                                .ToList();
            Console.WriteLine("\nCS Students (LINQ via repo):");
            csStudents.ForEach(s => Console.WriteLine($" * {s.Name}"));

            var courses = uow.Courses.GetAll().ToList();
            var enrollments = uow.Enrollments.GetAll().ToList();

            var courseCounts = courses
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    Enrolled = enrollments.Count(e => e.CourseId == c.Id)
                })
                .ToList();


            Console.WriteLine("\nCourses and enrollment counts:");
            foreach (var cc in courseCounts)
                Console.WriteLine($" - {cc.Title}: {cc.Enrolled} students");

            // Update student
            var s1 = uow.Students.GetById(student1.Id);
            s1.Name = "Khadija Khan";
            uow.Students.Update(s1);
            uow.SaveChanges();
            Console.WriteLine($"\nUpdated student name to: {uow.Students.GetById(student1.Id).Name}");

            // Delete an enrollment
            var toRemove = uow.Enrollments.Find(e => e.StudentId == student2.Id.ToString() && e.CourseId == course1.Id).FirstOrDefault();
            if (toRemove != null)
            {
                uow.Enrollments.Delete(toRemove);
                uow.SaveChanges();
                Console.WriteLine("\nRemoved an enrollment for Ahmed.");
            }
        }

        Console.WriteLine("\nFinished. Press any key to exit.");
        Console.ReadKey();
    }

}

