using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EF_Assignment_1.Context
{
    public class ITIDbContext: DbContext
    {

        public ITIDbContext(): base()
        {


        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; database=ITIDatabase; trusted_connection=true; TrustServerCertificate=true;");
        }

        public DbSet<Models.Course> Courses { get; set; }
        public DbSet<Models.Course_Inst> Course_Inst { get; set; }
        public DbSet<Models.Department> Departments { get; set; }
        public DbSet<Models.Instructor> Instructors { get; set; }
        public DbSet<Models.Student> Students { get; set; }
        public DbSet<Models.Stud_Course> Stud_Course { get; set; }
        public DbSet<Models.Topic> Topics { get; set; }
        

    }
}
