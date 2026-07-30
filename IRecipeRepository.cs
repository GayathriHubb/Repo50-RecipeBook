using System.Collections.Generic;
using RecipeBook.Models;

namespace RecipeBook.Repositories
{
    public interface IRecipeRepository
    {
        List<Recipe> GetAll();
        bool RecipeNameExists(string recipeName);
        void Add(Recipe recipe);
        void Update(Recipe recipe);
        void Delete(int id);
    }
}
