using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RecipeBook.Models;

namespace RecipeBook.Repositories
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly string ConnectionString;

        public RecipeRepository()
        {
            this.ConnectionString = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\RecipeBook\Recipes.mdf;Integrated Security = True";
        }

        public RecipeRepository(string connectionString)
        {
            this.ConnectionString = connectionString;
        }

        public List<Recipe> GetAll()
        {
            List<Recipe> Recipes = new List<Recipe>();

            using (SqlConnection SqlCon = new SqlConnection(this.ConnectionString))
            {
                SqlCon.Open();

                string SelectQuery = "Select * From Recipes";

                using (SqlCommand SelectCommand = new SqlCommand(SelectQuery, SqlCon))
                {
                    SqlDataReader Reader = SelectCommand.ExecuteReader();
                    while (Reader.Read())
                    {
                        Recipe R = new Recipe();

                        R.Id = (int)Reader["Id"];
                        R.RecipeName = Reader["RecipeName"].ToString();
                        R.Category = Reader["Category"].ToString();
                        R.Ingredients = Reader["Ingredients"].ToString();
                        R.Process = Reader["Process"].ToString();
                        R.DateAdd = (Convert.ToDateTime(Reader["DateAdd"])).ToString("dd-MM-yyyy");
                        R.DateUpdate = Reader["DateUpdate"].ToString();
                        if (Reader["DateUpdate"] != DBNull.Value)
                        {
                            R.DateUpdate = (Convert.ToDateTime(Reader["DateUpdate"])).ToString("dd-MM-yyyy");
                        }
                        Recipes.Add(R);
                    }
                }
            }
            return Recipes;
        }

        public bool RecipeNameExists(string recipeName)
        {
            using (SqlConnection SqlCon = new SqlConnection(this.ConnectionString))
            {
                SqlCon.Open();

                string CheckQuery = "Select Count(*) From Recipes Where RecipeName = @rn";

                using (SqlCommand CheckCommand = new SqlCommand(CheckQuery, SqlCon))
                {
                    CheckCommand.Parameters.AddWithValue("@rn", recipeName);

                    int RowCount = 0;
                    object Result = CheckCommand.ExecuteScalar();
                    if (Result != DBNull.Value)
                    {
                        RowCount = Convert.ToInt32(Result);
                    }
                    return RowCount > 0;
                }
            }
        }

        public void Add(Recipe recipe)
        {
            using (SqlConnection SqlCon = new SqlConnection(this.ConnectionString))
            {
                SqlCon.Open();

                string InsertQuery = "Insert into Recipes (RecipeName, Category, Ingredients, Process, DateAdd) Values (@rn, @cat, @ing, @proc, @dateadd)";

                using (SqlCommand InsertCommand = new SqlCommand(InsertQuery, SqlCon))
                {
                    InsertCommand.Parameters.AddWithValue("@rn", recipe.RecipeName);
                    InsertCommand.Parameters.AddWithValue("@ing", recipe.Ingredients);
                    InsertCommand.Parameters.AddWithValue("@proc", recipe.Process);
                    InsertCommand.Parameters.AddWithValue("@cat", recipe.Category);
                    InsertCommand.Parameters.AddWithValue("@dateadd", DateTime.Now);
                    InsertCommand.ExecuteNonQuery();
                }
            }
        }

        public void Update(Recipe recipe)
        {
            using (SqlConnection SqlCon = new SqlConnection(this.ConnectionString))
            {
                SqlCon.Open();

                string UpdateQuery = "Update Recipes Set RecipeName = @rn, Category = @cat, Ingredients = @ing, Process = @proc, DateUpdate = @dateup Where Id = @id";

                using (SqlCommand UpdateCommand = new SqlCommand(UpdateQuery, SqlCon))
                {
                    UpdateCommand.Parameters.AddWithValue("@rn", recipe.RecipeName);
                    UpdateCommand.Parameters.AddWithValue("@ing", recipe.Ingredients);
                    UpdateCommand.Parameters.AddWithValue("@proc", recipe.Process);
                    UpdateCommand.Parameters.AddWithValue("@cat", recipe.Category);
                    UpdateCommand.Parameters.AddWithValue("@dateup", DateTime.Now);
                    UpdateCommand.Parameters.AddWithValue("@id", recipe.Id);
                    UpdateCommand.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection SqlCon = new SqlConnection(this.ConnectionString))
            {
                SqlCon.Open();

                string DeleteQuery = "Delete From Recipes Where Id = @id";

                using (SqlCommand DeleteCommand = new SqlCommand(DeleteQuery, SqlCon))
                {
                    DeleteCommand.Parameters.AddWithValue("@id", id);
                    DeleteCommand.ExecuteNonQuery();
                }
            }
        }
    }
}
