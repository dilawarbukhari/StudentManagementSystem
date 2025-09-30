using Microsoft.EntityFrameworkCore;
using Student_Application.Data_Models;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace Student_Application.Dbcontext
{
    public class StudentDbcontext : DbContext
    {
        public StudentDbcontext(DbContextOptions<StudentDbcontext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Class> Classes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    }
}
