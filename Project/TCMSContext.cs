using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Project
{
    internal class TCMSContext : DbContext
    {
        public DbSet<Secretary> Secretaries { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=localhost\SQLEXPRESS;Database=TCMSDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
