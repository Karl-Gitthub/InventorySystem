using Azure.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Models
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }
        [Required, MaxLength(50)]
        public string AssetCode { get; set; }
        [MaxLength(50)]
        public string PropertyNo { get; set; }
        [Required, MaxLength(250)]
        public string Description { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName= "decimal(18,2)")]
        public decimal AcquisitionCost { get; set; }
        public DateTime? DateAcquired { get; set; }
        
        // Foreign keys
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }
        public int AreadId { get; set; }
        public Area Area { get; set; }
        public int StatusId { get; set; }
        public AssetStatus Status { get; set; }

    }
}
