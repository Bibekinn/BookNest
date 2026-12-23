using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using BookNest.Data;
using BookNest.Security;

namespace BookNest.Admin
{
    public partial class Categories : Page
    {
        private readonly CategoryRepository _repository = new CategoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this) || !Page.IsValid)
            {
                return;
            }

            string categoryName = CategoryNameBox.Text.Trim();
            string description = DescriptionBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                ShowError("Please enter a category name.");
                return;
            }

            if (categoryName.Length > 100 || description.Length > 500)
            {
                ShowError("One or more fields are longer than allowed.");
                return;
            }

            int categoryId;
            bool isEdit = int.TryParse(CategoryIdField.Value, out categoryId) && categoryId > 0;

            try
            {
                if (isEdit)
                {
                    bool updated = _repository.Update(categoryId, categoryName, description);
                    if (!updated)
                    {
                        ShowError("The selected category could not be found. It may have been deleted.");
                        ResetForm();
                        BindCategories();
                        return;
                    }

                    ShowSuccess("Category updated successfully.");
                }
                else
                {
                    _repository.Create(categoryName, description);
                    ShowSuccess("Category added successfully.");
                }

                ResetForm();
                BindCategories();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ShowError("A category with this name already exists.");
                }
                else
                {
                    ShowError("We could not save the category right now. Please try again.");
                }
            }
            catch (Exception)
            {
                ShowError("We could not save the category right now. Please try again.");
            }
        }

        protected void CategoriesGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            int categoryId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out categoryId) || categoryId <= 0)
            {
                ShowError("The selected category is not valid.");
                return;
            }

            if (e.CommandName == "EditCategory")
            {
                LoadCategory(categoryId);
            }
            else if (e.CommandName == "DeleteCategory")
            {
                DeleteCategory(categoryId);
            }
        }

        protected void CancelButton_Click(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            ResetForm();
        }

        private void LoadCategory(int categoryId)
        {
            try
            {
                Category category = _repository.GetById(categoryId);
                if (category == null)
                {
                    ShowError("The selected category could not be found. It may have been deleted.");
                    BindCategories();
                    return;
                }

                CategoryIdField.Value = category.CategoryID.ToString();
                CategoryNameBox.Text = category.CategoryName;
                DescriptionBox.Text = category.Description;
                FormTitleLabel.Text = "Edit Category";
                SaveButton.Text = "Update Category";
                CancelButton.Visible = true;
            }
            catch (Exception)
            {
                ShowError("We could not load the selected category right now. Please try again.");
            }
        }

        private void DeleteCategory(int categoryId)
        {
            try
            {
                bool deleted = _repository.Delete(categoryId);
                if (!deleted)
                {
                    ShowError("The selected category could not be found. It may have already been deleted.");
                }
                else
                {
                    ShowSuccess("Category deleted successfully.");
                }

                if (CategoryIdField.Value == categoryId.ToString())
                {
                    ResetForm();
                }

                BindCategories();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowError("This category cannot be deleted because one or more books use it. Reassign or delete those books first.");
                }
                else
                {
                    ShowError("We could not delete the category right now. Please try again.");
                }
            }
            catch (Exception)
            {
                ShowError("We could not delete the category right now. Please try again.");
            }
        }

        private void BindCategories()
        {
            try
            {
                CategoriesGrid.DataSource = _repository.GetAll();
                CategoriesGrid.DataBind();
            }
            catch (Exception)
            {
                ShowError("We could not load categories right now. Please try again.");
            }
        }

        private void ResetForm()
        {
            CategoryIdField.Value = string.Empty;
            CategoryNameBox.Text = string.Empty;
            DescriptionBox.Text = string.Empty;
            FormTitleLabel.Text = "Add Category";
            SaveButton.Text = "Add Category";
            CancelButton.Visible = false;
        }

        private void ShowSuccess(string message)
        {
            MessageLabel.Text = Server.HtmlEncode(message);
            MessagePanel.CssClass = "alert alert-success mt-4";
            MessagePanel.Visible = true;
        }

        private void ShowError(string message)
        {
            MessageLabel.Text = Server.HtmlEncode(message);
            MessagePanel.CssClass = "alert alert-danger mt-4";
            MessagePanel.Visible = true;
        }
    }
}
