using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Migration_MVC.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext():base("DefaultConnection")
        {
        }
        public DbSet<Customer> Customers { get; set; }
    }
}