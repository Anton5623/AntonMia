using MongoDB.Driver;
using FlashmobServiceWebAPI.Data;
using FlashmobServiceWebAPI.Interfaces;
using FlashmobServiceWebAPI.Models;
using MongoDB.Bson;

namespace FlashmobServiceWebAPI.Repositories
{
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _collection;
        private readonly ILogger<MongoUserRepository> _logger;

        public MongoUserRepository(MongoDbContext context, ILogger<MongoUserRepository> logger)
        {
            _collection = context.Users;
            _logger = logger;
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            try
            {
                _logger.LogInformation($"Пошук користувача за email: {email}");
                var result = await _collection.Find(u => u.Email == email)
                    .FirstOrDefaultAsync();
                _logger.LogInformation($"Результат пошуку: {(result != null ? "Знайдено" : "Не знайдено")}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка пошуку користувача за email: {email}");
                throw;
            }
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Отримання всіх користувачів");
                return await _collection.Find(_ => true).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка отримання всіх користувачів");
                throw;
            }
        }

        public async Task<User> GetByIdAsync(string id)
        {
            try
            {
                _logger.LogInformation($"Отримання користувача за ID: {id}");
                return await _collection.Find(u => u.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка отримання користувача за ID: {id}");
                throw;
            }
        }

        public async Task<User> CreateAsync(User entity)
        {
            try
            {
                _logger.LogInformation($"Створення нового користувача: {entity.Email}");

                // Генеруємо ID якщо він порожній
                if (string.IsNullOrEmpty(entity.Id))
                {
                    entity.Id = ObjectId.GenerateNewId().ToString();
                }

                // Встановлюємо час створення
                entity.CreatedAt = DateTime.UtcNow;

                await _collection.InsertOneAsync(entity);
                _logger.LogInformation($"Користувач успішно створений: {entity.Id}");
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка створення користувача: {entity.Email}");
                throw;
            }
        }

        public async Task<User> UpdateAsync(string id, User entity)
        {
            try
            {
                _logger.LogInformation($"Оновлення користувача: {id}");
                await _collection.ReplaceOneAsync(u => u.Id == id, entity);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка оновлення користувача: {id}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                _logger.LogInformation($"Видалення користувача: {id}");
                var result = await _collection.DeleteOneAsync(u => u.Id == id);
                return result.DeletedCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка видалення користувача: {id}");
                throw;
            }
        }
    }
}