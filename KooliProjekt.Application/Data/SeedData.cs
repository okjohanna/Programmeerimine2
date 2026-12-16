using System.Linq;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        public static void Generate(ApplicationDbContext context)
        {
            if (context.Users.Any())
            {
                return; // Data already exists, no need to seed
            }

            SeedUsers(context);
            SeedTodoLists(context);
            SeedTodoItems(context);            
        }

        private static void SeedUsers(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var user = new User
                {
                    UserName = $"User {i}",
                    Email = $"user{i}@example.com",
                    PasswordHash = $"PasswordHash{i}"
                };
                context.Users.Add(user);
            }

            context.SaveChanges();
        }

        private static void SeedTodoLists(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var list = new TodoList
                {
                    Title = $"List {i}",
                    UserId = i
                };
                context.TodoLists.Add(list);
            }

            context.SaveChanges();
        }

        private static void SeedTodoItems(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var item = new TodoItem
                {
                    Title = $"Item {i}",
                    TodoListId = i
                };
                context.TodoItems.Add(item);
            }

            context.SaveChanges();
        }
    }
}
