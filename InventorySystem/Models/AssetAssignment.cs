using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Models
{
    public class AssetAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        public int AssetId { get; set; }

        public int PersonId { get; set; }

        public DateTime DateAssigned { get; set; }

        public DateTime? DateReturned { get; set; }

        // Navigation properties
        public Asset Asset { get; set; }

        public Person Person { get; set; }
    }
}
