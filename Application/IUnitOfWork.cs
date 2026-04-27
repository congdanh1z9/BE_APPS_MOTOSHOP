using Application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public interface IUnitOfWork
    {
        public IAccountRepository accountRepository { get; }
        public ICarRepository carRepository { get; }
        public ICategoryRepository categoryRepository { get; }
        public IImageCarRepository imageCarRepository { get; }
        Task<int> SaveChangeAsync();
    }
}
