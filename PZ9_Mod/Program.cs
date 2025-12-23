
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PZ9_Mod.Mappings;
using PZ9_Mod.Models;
using PZ9_Mod.Repositories;
using PZ9_Mod.Services;

namespace PZ9_Mod
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
                ));

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
            builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
            builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
            builder.Services.AddScoped<IStepRepository, StepRepository>();
            builder.Services.AddScoped<IRecipeService, RecipeService>();

            builder.Services.AddAutoMapper(typeof(Program).Assembly);

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandler.ExceptionHandler>();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.EnsureCreated();
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();


            app.MapControllers();
            app.Run();
        }

        private static void FillDb(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            if (!context.Recipes.Any())
            {
                var recipes = new List<Recipe>
                {
                    new Recipe
                    {
                        Title = "Драники",
                        Description = "Обычные картофельные драники",
                        CookingTime = 50,
                        Servings = 4,
                        Ingredients = new List<Ingredient>
                        {
                            new Ingredient { Name = "Картошка", Quantity = "400 г" },
                            new Ingredient { Name = "Мука", Quantity = "100 г" },
                            new Ingredient { Name = "Яйцо", Quantity = "1 шт" },
                            new Ingredient { Name = "Соль", Quantity = "По вкусу" }
                        },
                        Steps = new List<Step>
                        {
                            new Step { Order = 1, Instruction = "Натереть картошку на тёрке" },
                            new Step { Order = 2, Instruction = "Выжать натёртый картофель" },
                            new Step { Order = 3, Instruction = "Добавить соль, яйцо и муку" },
                            new Step { Order = 4, Instruction = "Перемешать" },
                            new Step { Order = 5, Instruction = "Обжарить на каждой стороне по 3 минуты на разогретом масле" }
                        }
                    },
                    new Recipe
                    {
                        Title = "Оливье",
                        Description = "Зимний салат",
                        CookingTime = 60,
                        Servings = 6,
                        Ingredients = new List<Ingredient>
                        {
                            new Ingredient { Name = "Картофель", Quantity = "4 шт" },
                            new Ingredient { Name = "Горох", Quantity = "2 банки" },
                            new Ingredient { Name = "Яйца", Quantity = "4 шт" },
                            new Ingredient { Name = "Огурцы соленые", Quantity = "5 шт" },
                            new Ingredient { Name = "Колбаса", Quantity = "800 г" },
                            new Ingredient { Name = "Майонез", Quantity = "200 г" },
                            new Ingredient { Name = "Соль", Quantity = "По вкусу" }
                        },
                        Steps = new List<Step>
                        {
                            new Step { Order = 1, Instruction = "Отварить картофель и яйца" },
                            new Step { Order = 2, Instruction = "Нарезать все ингредиенты кубиками" },
                            new Step { Order = 3, Instruction = "Заправить майонезом" }
                        }
                    },

                    new Recipe
                    {
                        Title = "Пельмени",
                        Description = "Пельмени",
                        CookingTime = 60,
                        Servings = 6,
                        Ingredients = new List<Ingredient>
                        {
                            new Ingredient { Name = "Тесто", Quantity = "500 г" },
                            new Ingredient { Name = "Фарш", Quantity = "350 г" },
                            new Ingredient { Name = "Лук", Quantity = "100 г" },
                            new Ingredient { Name = "Соль", Quantity = "По вкусу" }
                        },
                        Steps = new List<Step>
                        {
                            new Step {Order = 1, Instruction = "Превратить лук в кашу"},
                            new Step {Order = 2, Instruction = "Смешать лук, фарш и соль"},
                            new Step {Order = 3, Instruction = "Нарезать тесто на равные кружки"},
                            new Step {Order = 4, Instruction = "Завернуть начинку в тесто"},
                            new Step {Order = 5, Instruction = "Заморозить пельмени"},
                            new Step {Order = 6, Instruction = "Варить 5 минут в кипящей воде"}
                        }
                    },

                    new Recipe
                    {
                        Title = "Борщ",
                        Description = "Борщ с капустой",
                        CookingTime = 60,
                        Servings = 6
                    },

                    new Recipe
                    {
                        Title = "Курица в духовке",
                        Description = "Курица в духовке с картофелем",
                        CookingTime = 60,
                        Servings = 6
                    }
                };

                context.Recipes.AddRange(recipes);
                context.SaveChanges();
            }
        }
    }
}
