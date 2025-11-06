using ASSUGNMENT_MODULE_2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Repositories
{
    public  class Repository<T> : RepositoryBase<T> where T : class
    {
        public Repository(DataContext context) : base(context) { }
    }
}
