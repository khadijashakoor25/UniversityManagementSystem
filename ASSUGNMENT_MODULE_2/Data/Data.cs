using ASSUGNMENT_MODULE_2;
using ASSUGNMENT_MODULE_2.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
namespace ASSUGNMENT_MODULE_2.Data
{
    //EF codefirst dbcontext
        public class DataContext : DbContext
    {
        public DataContext() : base("name = ASSUGNMENT_MODULE_2")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<DataContext>());
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Instrutor has many departments ?
            modelBuilder.Entity<Instructor>().HasMany(i => i.Departments).WithOptional(d => d.Head);
        }
    }

}
