using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Models
{
    public class AssetTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int AssetId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ActionType { get; set; }

        public DateTime TransactionDate { get; set; }

        [MaxLength(500)]
        public string Remarks { get; set; }

        public Asset Asset { get; set; }
    }
}
