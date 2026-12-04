using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EduLib
{
    public partial class EduContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = Edu; Trusted_Connection = True; TrustServerCertificate = True"));
            }
        }
    }
}
