using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WidgetsForSchool.Models;

namespace WidgetsForSchool
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClassRoom>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Student>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Teacher>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Teacher>()
                .Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(20);
            modelBuilder.Entity<Teacher>()
                .Property(x => x.Subject)
                .IsRequired()
                .HasMaxLength(60);
            modelBuilder.Entity<Student>()
                .Property(x=>x.Name)
                .IsRequired()
                .HasMaxLength(60);
            modelBuilder.Entity<ClassRoom>()
                .Property(x => x.Capacity)
                .IsRequired();
        }
    }
}
