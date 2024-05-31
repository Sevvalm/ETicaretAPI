using ETicaretAPI.Application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretAPI.Application.IRepositories.IFile
{
    public interface IFileWriteRepository : IWriteRepository<ETicaretAPI.Domain.Entities.File>
    {
    }
}
