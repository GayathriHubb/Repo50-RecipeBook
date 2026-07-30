using System.Collections.Generic;
using RecipeBook.Models;
using RecipeBook.Repositories;

namespace RecipeBook.Services
{
    public class RecipeService
    {
        private readonly IRecipeRepository Repository;

        public RecipeService(IRecipeRepository repository)
        {
            this.Repository = repository;
        }

        public List<Recipe> GetAllRecipes()
        {
            return this.Repository.GetAll();
        }

        public bool IsValidRecipe(string recipeName, string ingredients, string process)
        {
            if (string.IsNullOrWhiteSpace(recipeName) || string.IsNullOrWhiteSpace(ingredients) || string.IsNullOrWhiteSpace(process))
            {
                return false;
            }
            return true;
        }

        public string AddRecipe(Recipe recipe)
        {
            if (!this.IsValidRecipe(recipe.RecipeName, recipe.Ingredients, recipe.Process))
            {
                return "Please fill in all fields.";
            }

            if (this.Repository.RecipeNameExists(recipe.RecipeName.Trim()))
            {
                return $"Recipe Name: {recipe.RecipeName.Trim()} is existing already";
            }

            this.Repository.Add(recipe);
            return null;
        }

        public string UpdateRecipe(Recipe recipe)
        {
            if (!this.IsValidRecipe(recipe.RecipeName, recipe.Ingredients, recipe.Process))
            {
                return "Please fill in all fields.";
            }

            this.Repository.Update(recipe);
            return null;
        }

        public string DeleteRecipe(int id, string recipeName, string ingredients, string process)
        {
            if (!this.IsValidRecipe(recipeName, ingredients, process))
            {
                return "Please fill in all fields.";
            }

            this.Repository.Delete(id);
            return null;
        }
    }
}
