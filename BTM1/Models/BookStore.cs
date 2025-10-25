using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace BTM1.Models
{
    public partial class BookStore : DbContext
    {
        public BookStore()
            : base("name=BookStore")
        {
        }

        public virtual DbSet<TINTUC> TINTUCs { get; set; }
        public virtual DbSet<THELOAITIN> THELOAITINs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<THELOAITIN>()
                .HasOptional(e => e.TINTUC)
                .WithRequired(e => e.THELOAITIN);
        }
    }
}
