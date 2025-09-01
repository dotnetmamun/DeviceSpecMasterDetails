using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace DeviceSpecMasterDetails.Models
{
    public enum DeviceType { Mobile = 1, Tab }
    public class Device
    {
        public int DeviceId { get; set; }
        [Required, StringLength(40)]
        public string DeviceName { get; set; } = default!;
        [Required, EnumDataType(typeof(DeviceType))]
        public DeviceType DeviceType { get; set; } 
        [Required, Column(TypeName = "date")]
        public DateTime? RealeseDate { get; set; }
        [Required, Column(TypeName = "money")]
        public decimal Price { get; set; }
        [Required, StringLength(40)]
        public string Picture { get; set; } = default!;
        public bool InStock { get; set; }
        public virtual ICollection<Spec> Specs { get; set; } = new List<Spec>();
    }
    public class Spec
    {
        public int SpecId { get; set; }
        [Required, StringLength(40)]
        public string SpecName { get; set; } = default!;
        [Required, StringLength(40)]
        public string Value { get; set; } = default!;
        [Required, ForeignKey("Device")]
        public int DeviceId { get; set; }
        public virtual Device? Device { get; set; } = default!;
    }
    public class CommonSpec
    {
        public int CommonSpecId { get; set; }
        [Required, StringLength(40)]
        public string SpecName { get; set; } = default!;
    }
    public class DeviceDbContext(DbContextOptions<DeviceDbContext> options) : DbContext(options) 
    { 
        public DbSet<Device> Devices { get; set; }
        public DbSet<Spec> Specs { get; set; }
        public DbSet<CommonSpec> CommonSpecs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed only if not exists
            modelBuilder.Entity<CommonSpec>().HasData(
                new CommonSpec { CommonSpecId = 1, SpecName = "RAM" },
                new CommonSpec { CommonSpecId = 2, SpecName = "Storage" },
                new CommonSpec { CommonSpecId = 3, SpecName = "Battery" },
                new CommonSpec { CommonSpecId = 4, SpecName = "Camera" }
            );
        }


    }


}

