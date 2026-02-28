using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface ISupplierRepository
    {
        IEnumerable<Supplier> GetAll();
        IEnumerable<Supplier> Search(string keyword);
        void Add(Supplier supplier);
        void Update(Supplier supplier);
        void Delete(int id);
        void Delete(string id);
    }
}
