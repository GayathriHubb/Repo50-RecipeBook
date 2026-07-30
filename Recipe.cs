using System;

namespace RecipeBook.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string RecipeName { get; set; }
        public string Category { get; set; }
        public string Ingredients { get; set; }
        public string Process { get; set; }
        public string DateAdd { get; set; }
        public string DateUpdate { get; set; }

        public Recipe() { }

        public Recipe(int id, string recipeName, string ingredients, string process)
        {
            Id = id;
            RecipeName = recipeName;
            Ingredients = ingredients;
            Process = process;
        }

        public override string ToString()
        {
            return RecipeName;
        }
    }
}
