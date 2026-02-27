using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LinqToDB;
using LinqToDB.Async;
using bbbbb.Project.Core.Entities;
using bbbbb.Project.Core.Repositories;
using bbbbb.Project.Core.DataAccess.Models;

namespace bbbbb.Project.Infrastructure.DataAccess
{
    public class SqlUserRepository : IUserRepository
    {
        private readonly IDataContextFactory<ToDoDataContext> _factory;

        public SqlUserRepository(IDataContextFactory<ToDoDataContext> factory)
        {
            _factory = factory;
        }

        public async Task AddAsync(ToDoUser user, CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();
            var model = ModelMapper.MapToModel(user);
            await db.InsertAsync(model, token: ct);
        }

        public async Task<ToDoUser?> GetByTelegramIdAsync(long telegramId, CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();
            var model = await db.ToDoUsers
                .Where(u => u.TelegramUserId == telegramId)
                .FirstOrDefaultAsync(ct);

            return model != null ? ModelMapper.MapFromModel(model) : null;
        }

        public async Task<IReadOnlyList<ToDoUser>> GetUsers(CancellationToken ct)
        {
            using var db = _factory.CreateDataContext();
            var models = await db.ToDoUsers.ToListAsync(ct);
            return models.Select(ModelMapper.MapFromModel).ToList();
        }
    }
}