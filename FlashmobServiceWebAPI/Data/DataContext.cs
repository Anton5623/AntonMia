using FlashmobServiceWebAPI.Models;
using FlashmobServiceWebAPI.Models.Enums;

namespace FlashmobServiceWebAPI.Data
{
    public class DataContext
    {
        public List<User> Users { get; set; } = new();
        public List<Flashmob> Flashmobs { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        public DataContext()
        {
            // Початкові дані для тестування
            Users.AddRange(new List<User>
            {
                new User { Id = "1", Name = "Іван Петренко", Email = "ivan@example.com", Phone = "+380501234567" },
                new User { Id = "2", Name = "Марія Коваленко", Email = "maria@example.com", Phone = "+380671234567" }
            });

            Categories.AddRange(new List<Category>
            {
                new Category { Id = "1", Name = "Танці", Description = "Танцювальні флешмоби" },
                new Category { Id = "2", Name = "Музика", Description = "Музичні виступи" },
                new Category { Id = "3", Name = "Мистецтво", Description = "Мистецькі перформанси" }
            });

            Flashmobs.AddRange(new List<Flashmob>
            {
                new Flashmob {
                    Id = "1",
                    Title = "Танцювальний флешмоб у центрі",
                    Description = "Масовий танцювальний флешмоб з сучасними танцями",
                    Location = "Київ, Майдан Незалежності",
                    EventDate = DateTime.Now.AddDays(7),
                    OrganizerId = "1",
                    CategoryId = "1",
                    Status = FlashmobStatus.Scheduled,
                    ExpectedParticipants = 100
                }
            });
        }
    }
}