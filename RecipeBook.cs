using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RecipeBook.Models;
using RecipeBook.Repositories;
using RecipeBook.Services;

namespace RecipeBook
{
    public partial class Form1Recipes : Form
    {
        private readonly RecipeService Service;

        public Form1Recipes()
        {
            InitializeComponent();
            this.Service = new RecipeService(new RecipeRepository());
        }

        private void Form1Recipe_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    DisplayRecipes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Load - Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Recipe NewRecipe = new Recipe
            {
                RecipeName = TxtBxRecipeName.Text.Trim(),
                Category = TxtBxCategory.Text.Trim(),
                Ingredients = TxtBxIngredients.Text.Trim(),
                Process = TxtBxProcess.Text.Trim()
            };

            string ErrorMessage = this.Service.AddRecipe(NewRecipe);
            if (ErrorMessage != null)
            {
                MessageBox.Show(ErrorMessage, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DisplayRecipes();
            MessageBox.Show("Recipe Added Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!this.Service.IsValidRecipe(TxtBxRecipeName.Text, TxtBxIngredients.Text, TxtBxProcess.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            DialogResult Dr = MessageBox.Show($"Are you sure you want to Update this Recipe at Id: {getid}?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (Dr == DialogResult.Yes)
            {
                Recipe UpdatedRecipe = new Recipe
                {
                    Id = getid,
                    RecipeName = TxtBxRecipeName.Text.Trim(),
                    Category = TxtBxCategory.Text.Trim(),
                    Ingredients = TxtBxIngredients.Text.Trim(),
                    Process = TxtBxProcess.Text.Trim()
                };

                this.Service.UpdateRecipe(UpdatedRecipe);

                DisplayRecipes();
                MessageBox.Show("Recipe Updated Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!this.Service.IsValidRecipe(TxtBxRecipeName.Text, TxtBxIngredients.Text, TxtBxProcess.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            DialogResult Dr = MessageBox.Show($"Are you sure you want to Delete this Recipe at Id: {getid}?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (Dr == DialogResult.Yes)
            {
                this.Service.DeleteRecipe(getid, TxtBxRecipeName.Text, TxtBxIngredients.Text, TxtBxProcess.Text);
                DisplayRecipes();
                MessageBox.Show("Recipe Deleted Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        int getid;
        private void DGVRecipes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = DGVRecipes.Rows[e.RowIndex];

                    getid = Convert.ToInt32(row.Cells[0].Value);
                    TxtBxRecipeName.Text = row.Cells["RecipeName"].Value.ToString();
                    TxtBxCategory.Text = row.Cells["Category"].Value.ToString();
                    TxtBxIngredients.Text = row.Cells["Ingredients"].Value.ToString();
                    TxtBxProcess.Text = row.Cells["Process"].Value.ToString();
                }
            } 
            catch (Exception ex)
            { 
                MessageBox.Show(ex.Message, "CellClick - Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void DisplayRecipes()
        {
            List<Recipe> lstrecipes = this.Service.GetAllRecipes();
            DGVRecipes.DataSource = lstrecipes;

            DGVRecipes.Columns["Process"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void ClearFields()
        {
            TxtBxRecipeName.Clear();
            TxtBxIngredients.Clear();
            TxtBxProcess.Clear();
            TxtBxCategory.Clear();
            DGVRecipes.ClearSelection();
        }
    }
}
