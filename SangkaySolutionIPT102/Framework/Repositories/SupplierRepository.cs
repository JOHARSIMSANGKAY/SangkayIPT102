using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly AppDbContext _context;

        public SupplierRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Supplier> GetAll()
        {
            using var conn = _context.CreateConnection();
            return conn.Query<Supplier>(
                "GetAllSuppliers",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Supplier> Search(string keyword)
        {
            using var conn = _context.CreateConnection();
            return conn.Query<Supplier>(
                "SearchSuppliers",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Supplier supplier)
        {
            using var conn = _context.CreateConnection();
            conn.Execute(
                "AddSuppliers",
                new
                {
                    supplier.SupplierId,
                    supplier.SupplierCode,
                    supplier.SupplierTitle,
                    supplier.SupplierCredit
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Supplier supplier)
        {
            using var conn = _context.CreateConnection();
            conn.Execute(
                "UpdateSuppliers",
                new {
                    
                    supplier.SupplierId,
                    supplier.SupplierCode,
                    supplier.SupplierTitle,
                    supplier.SupplierCredit
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var conn = _context.CreateConnection();
            conn.Execute(
                "DeleteSuppliers",
                new { SupplierIdPK = id },
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(string id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteSuppliers",
                new { SupplierId = id},
                commandType: CommandType.StoredProcedure);

        }
    }
}