using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Models
{
    public class Supplier
    {
        public int SupplierIdPK { get; set; }   // Primary Key in SQL
        public string? SupplierId { get; set; }
        public string? SupplierCode { get; set; }
        public string? SupplierTitle { get; set; }
        public double SupplierCredit { get; set; }
    }
}