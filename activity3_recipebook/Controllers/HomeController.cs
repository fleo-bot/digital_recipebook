using Microsoft.AspNetCore.Mvc;
using activity3_recipebook.Models;

namespace activity3_recipebook.Controllers
{
    public class HomeController : Controller
    {
        private List<RecipeModel> GetRecipes()
        {
            return new List<RecipeModel>
            {
                new RecipeModel
                {
                    Id = 1,
                    Title = "Adobo",
                    Category = "Filipino",
                    Description = "A classic Filipino dish of meat braised in vinegar and soy sauce.",
                    Emoji = "🍖",
                    Difficulty = "Easy",
                    Time = "45 mins",
                    Ingredients = new List<string>
                    {
                        "1 kg chicken",
                        "1/2 cup soy sauce",
                        "1/2 cup vinegar",
                        "1 head garlic",
                        "3 bay leaves",
                        "1 tsp black pepper"
                    },
                    Steps = new List<string>
                    {
                        "Combine chicken, soy sauce, vinegar, garlic, and bay leaves.",
                        "Marinate for 30 minutes.",
                        "Cook over medium heat until chicken is tender.",
                        "Serve with steamed rice."
                    }
                },
                new RecipeModel
                {
                    Id = 2,
                    Title = "Sinigang",
                    Category = "Filipino",
                    Description = "A sour tamarind-based soup with vegetables and meat.",
                    Emoji = "🍲",
                    Difficulty = "Medium",
                    Time = "60 mins",
                    Ingredients = new List<string>
                    {
                        "1 kg pork ribs",
                        "1 pack sinigang mix",
                        "2 tomatoes",
                        "1 onion",
                        "1 bundle kangkong",
                        "2 pieces eggplant",
                        "6 cups water"
                    },
                    Steps = new List<string>
                    {
                        "Boil pork ribs in water until tender.",
                        "Add tomatoes and onion.",
                        "Add sinigang mix and stir well.",
                        "Add vegetables and cook for 5 minutes.",
                        "Serve hot."
                    }
                },
                new RecipeModel
                {
                    Id = 3,
                    Title = "Pancit Canton",
                    Category = "Filipino",
                    Description = "Stir-fried noodles with vegetables and meat.",
                    Emoji = "🍜",
                    Difficulty = "Easy",
                    Time = "30 mins",
                    Ingredients = new List<string>
                    {
                        "250g canton noodles",
                        "200g chicken breast",
                        "1 cup cabbage",
                        "1 cup carrots",
                        "3 tbsp soy sauce",
                        "2 tbsp oyster sauce",
                        "3 cloves garlic"
                    },
                    Steps = new List<string>
                    {
                        "Saute garlic and add chicken.",
                        "Add vegetables and stir fry.",
                        "Add noodles and sauces.",
                        "Mix well and serve with calamansi."
                    }
                },
                new RecipeModel
                {
                    Id = 4,
                    Title = "Leche Flan",
                    Category = "Dessert",
                    Description = "A creamy caramel custard dessert loved by Filipinos.",
                    Emoji = "🍮",
                    Difficulty = "Medium",
                    Time = "90 mins",
                    Ingredients = new List<string>
                    {
                        "10 egg yolks",
                        "1 can condensed milk",
                        "1 can evaporated milk",
                        "1 tsp vanilla extract",
                        "1 cup sugar (for caramel)"
                    },
                    Steps = new List<string>
                    {
                        "Melt sugar in llanera to make caramel.",
                        "Mix egg yolks, condensed milk, evaporated milk, and vanilla.",
                        "Pour mixture over caramel.",
                        "Steam for 45 minutes.",
                        "Let cool and flip onto a plate."
                    }
                },
                new RecipeModel
                {
                    Id = 5,
                    Title = "Fried Rice",
                    Category = "Rice",
                    Description = "Leftover rice stir-fried with garlic, eggs, and vegetables.",
                    Emoji = "🍚",
                    Difficulty = "Easy",
                    Time = "15 mins",
                    Ingredients = new List<string>
                    {
                        "3 cups leftover rice",
                        "3 eggs",
                        "4 cloves garlic",
                        "2 tbsp soy sauce",
                        "1 cup mixed vegetables",
                        "Salt and pepper to taste"
                    },
                    Steps = new List<string>
                    {
                        "Saute garlic in oil until golden.",
                        "Add eggs and scramble.",
                        "Add rice and mix well.",
                        "Add vegetables and soy sauce.",
                        "Season with salt and pepper."
                    }
                },
                new RecipeModel
                {
                    Id = 6,
                    Title = "Halo-Halo",
                    Category = "Dessert",
                    Description = "A refreshing Filipino shaved ice dessert with mixed toppings.",
                    Emoji = "🍧",
                    Difficulty = "Easy",
                    Time = "15 mins",
                    Ingredients = new List<string>
                    {
                        "Shaved ice",
                        "Sweetened beans",
                        "Nata de coco",
                        "Leche flan",
                        "Ube ice cream",
                        "Evaporated milk",
                        "Pinipig"
                    },
                    Steps = new List<string>
                    {
                        "Layer all toppings in a tall glass.",
                        "Add shaved ice on top.",
                        "Pour evaporated milk.",
                        "Top with ube ice cream.",
                        "Mix and enjoy!"
                    }
                }
            };
        }

        public IActionResult Index()
        {
            var recipes = GetRecipes();
            return View(recipes);
        }

        public IActionResult Details(int id)
        {
            var recipe = GetRecipes().FirstOrDefault(r => r.Id == id);
            return View(recipe);
        }

        public IActionResult Category(string name)
        {
            var recipes = GetRecipes().Where(r => r.Category == name).ToList();
            ViewBag.CategoryName = name;
            return View(recipes);
        }

        public IActionResult Submit()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}