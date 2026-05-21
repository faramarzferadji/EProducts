using System;
using System.ComponentModel.DataAnnotations;

namespace Order.Api.Models
{
    public class OrderBatchFile
    {
        [Key]
        public int BatchFileId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
