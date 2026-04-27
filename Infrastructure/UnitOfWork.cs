using Application;
using Application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private readonly IAccountRepository _accountRepository;
        private readonly ICarRepository _carRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IImageCarRepository _imageCarRepository;
        public UnitOfWork(AppDbContext dbContext
                        , IAccountRepository accountRepository,
                          ICarRepository carRepository,
                          ICategoryRepository categoryRepository,
                          IImageCarRepository imageCarRepository)
        {
            _dbContext = dbContext;
            _accountRepository = accountRepository;
            _carRepository = carRepository;
            _categoryRepository = categoryRepository;
            _imageCarRepository = imageCarRepository;
        }

        public IAccountRepository accountRepository => _accountRepository;
        public ICarRepository carRepository => _carRepository;
        public ICategoryRepository categoryRepository => _categoryRepository;
        public IImageCarRepository imageCarRepository => _imageCarRepository;

        public async Task<int> SaveChangeAsync() => await _dbContext.SaveChangesAsync();
    }
}
