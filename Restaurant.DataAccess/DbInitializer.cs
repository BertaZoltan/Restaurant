using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess
{
    public class DbInitializer
    {
        public static void Initialize(RestaurantDbContext context, UserManager<User>? userManager = null)
        {
            context.Database.Migrate();

            if (userManager != null)
            {
                SeedUsersAsync(userManager).Wait();
            }

            if (!context.Tables.Any())
            {
                Table[] tables = [

                    new Table
                    {
                        Name = "1. asztal",
                        TableCode = "XSGH36"
                    },
                    new Table
                    {
                        Name = "2. asztal",
                        TableCode = "BDGDF4"
                    },
                    new Table
                    {
                        Name = "3. asztal",
                        TableCode = "K9L2M8"
                    },
                    new Table
                    {
                        Name = "4. asztal",
                        TableCode = "P4R7W1"
                    }

                ];

                context.Tables.AddRange(tables);
            }

            if (!context.Categories.Any() && !context.MenuItems.Any())
            {
                var soups = new Category { Name = "Levesek" };
                var mains = new Category { Name = "Főételek" };
                var desserts = new Category { Name = "Desszertek" };
                var drinks = new Category { Name = "Italok" };

                Category[] categories = [soups, mains, desserts, drinks];

                context.Categories.AddRange(categories);

                MenuItem[] menuItems = [

                    // Levesek
                    new MenuItem
                    {
                        Category = soups,
                        Name = "Húsleves gazdagon",
                        Description = "Hagyományos tyúkhúsleves csigatésztával, zöldségekkel és főtt hússal.",
                        Price = 1890,
                        IsAvailable = true
                    },
                    new MenuItem
                    {
                        Category = soups,
                        Name = "Alföldi gulyásleves",
                        Description = "Marhahúsból készült tartalmas leves csipetkével és friss kenyérrel.",
                        Price = 2490,
                        IsAvailable = true
                    },

                    // Főételek
                    new MenuItem
                    {
                        Category = mains,
                        Name = "Rántott csirkemell hasábburgonyával",
                        Description = "Frissen sült, ropogós bundás csirkemell filé fűszeres hasábburgonyával.",
                        Price = 3690,
                        IsAvailable = true
                    },
                    new MenuItem
                    {
                        Category = mains,
                        Name = "Marhapörkölt galuskával",
                        Description = "Vörösboros marhapörkölt házi szaggatott galuskával és csemegeuborkával.",
                        Price = 4290,
                        IsAvailable = true
                    },
                    new MenuItem
                    {
                        Category = mains,
                        Name = "Grillezett camembert áfonyalekvárral",
                        Description = "Roston sült camembert sajt jázmin rizzsel és házi áfonyalekvárral.",
                        Price = 3490,
                        IsAvailable = false
                    },

                    // Desszertek
                    new MenuItem
                    {
                        Category = desserts,
                        Name = "Somlói galuska",
                        Description = "Háromféle piskóta dióval, mazsolával, csokoládéöntettel és tejszínhabbal.",
                        Price = 1690,
                        IsAvailable = true
                    },
                    new MenuItem
                    {
                        Category = desserts,
                        Name = "Nutellás palacsinta (2 db)",
                        Description = "Frissen sült palacsinta bőséges mogyorókrémmel és porcukorral.",
                        Price = 1390,
                        IsAvailable = true
                    },

                    // Italok
                    new MenuItem
                    {
                        Category = drinks,
                        Name = "Házi bodzaszörp (0,5 l)",
                        Description = "Frissítő bodzavirág szörp citromkarikával és mentával.",
                        Price = 890,
                        IsAvailable = true
                    },
                    new MenuItem
                    {
                        Category = drinks,
                        Name = "Presszókávé",
                        Description = "100% arabica pörkölésű olasz eszpresszó.",
                        Price = 690,
                        IsAvailable = true
                    }

                ];

                context.MenuItems.AddRange(menuItems);

                context.SaveChanges();
            }
        }

        private static async Task SeedUsersAsync(UserManager<User> userManager)
        {
            var staffAccounts = new List<(string Email, string Name, string Password)>
            {
                ("staff1@restaurant.hu", "Kovács Anna", "Staff@123"),
                ("staff2@restaurant.hu", "Nagy Péter", "Staff@123")
            };

            foreach (var (email, name, password) in staffAccounts)
            {
                if (await userManager.FindByEmailAsync(email) is null)
                {
                    var user = new User
                    {
                        UserName = email,
                        Email = email,
                        Name = name
                    };
                    await userManager.CreateAsync(user, password);
                }
            }
        }

    }
}
