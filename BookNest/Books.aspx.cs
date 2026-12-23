using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BookNest.Data;

namespace BookNest
{
    public partial class Books : StorefrontPage
    {
        private readonly BookRepository _bookRepository = new BookRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Form != null)
            {
                Form.DefaultButton = FilterButton.UniqueID;
            }

            if (!IsPostBack)
            {
                LoadPage();
            }
        }

        protected void FilterButton_Click(object sender, EventArgs e)
        {
            string searchTerm = NormalizeSearch(SearchBox.Text);

            int categoryId;
            if (!int.TryParse(CategoryFilter.SelectedValue, out categoryId) || categoryId < 0)
            {
                categoryId = 0;
            }

            List<string> queryParts = new List<string>();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                queryParts.Add("q=" + HttpUtility.UrlEncode(searchTerm));
            }

            if (categoryId > 0)
            {
                queryParts.Add("category=" + categoryId);
            }

            string target = ResolveUrl("~/Books");
            if (queryParts.Count > 0)
            {
                target += "?" + string.Join("&", queryParts);
            }

            Response.Redirect(target, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadPage()
        {
            string searchTerm = NormalizeSearch(Request.QueryString["q"]);
            int categoryId = ParseCategoryId(Request.QueryString["category"]);
            SearchBox.Text = searchTerm;

            List<Category> categories = new List<Category>();
            bool categoriesLoadFailed = false;
            try
            {
                categories = _categoryRepository.GetAll();
            }
            catch (Exception)
            {
                categoriesLoadFailed = true;
                categoryId = 0;
                ShowMessage("We could not load category filters right now. Showing all books instead.");
            }

            if (!categoriesLoadFailed && categoryId > 0 && !categories.Exists(c => c.CategoryID == categoryId))
            {
                categoryId = 0;
            }

            BindCategories(categories, categoryId);
            ClearFiltersLink.Visible = !string.IsNullOrEmpty(searchTerm) || categoryId > 0;

            List<Book> books;
            bool booksLoadFailed = false;
            try
            {
                books = _bookRepository.Search(searchTerm, categoryId > 0 ? (int?)categoryId : null);
            }
            catch (Exception)
            {
                booksLoadFailed = true;
                books = new List<Book>();
                ShowMessage("We could not load books right now. Please try again.");
            }

            BooksRepeater.DataSource = books;
            BooksRepeater.DataBind();
            BooksRepeater.Visible = books.Count > 0;

            EmptyStatePanel.Visible = books.Count == 0 && !booksLoadFailed;
            if (EmptyStatePanel.Visible)
            {
                EmptyStateMessageLiteral.Text = !string.IsNullOrEmpty(searchTerm) || categoryId > 0
                    ? "No books matched your search or category filter. Try a different search or clear the filters."
                    : "No books are available right now. Please check back soon.";
            }

            ResultsSummaryLiteral.Text = booksLoadFailed
                ? "Books are unavailable right now."
                : BuildResultsSummary(books.Count, searchTerm, categoryId, categories);
        }

        private void BindCategories(List<Category> categories, int selectedCategoryId)
        {
            CategoryFilter.Items.Clear();
            CategoryFilter.Items.Add(new ListItem("All categories", "0"));

            foreach (Category category in categories)
            {
                CategoryFilter.Items.Add(new ListItem(category.CategoryName, category.CategoryID.ToString()));
            }

            ListItem selectedItem = CategoryFilter.Items.FindByValue(selectedCategoryId.ToString());
            if (selectedItem != null)
            {
                selectedItem.Selected = true;
            }
            else
            {
                CategoryFilter.SelectedIndex = 0;
            }
        }

        private static string BuildResultsSummary(int count, string searchTerm, int categoryId, List<Category> categories)
        {
            string countText = count == 1 ? "1 book" : count + " books";
            string categoryName = null;

            if (categoryId > 0)
            {
                Category category = categories.Find(c => c.CategoryID == categoryId);
                if (category != null)
                {
                    categoryName = category.CategoryName;
                }
            }

            if (!string.IsNullOrEmpty(searchTerm) && categoryName != null)
            {
                return countText + " matching \"" + searchTerm + "\" in " + categoryName + ".";
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                return countText + " matching \"" + searchTerm + "\".";
            }

            if (categoryName != null)
            {
                return countText + " in " + categoryName + ".";
            }

            return countText + " available.";
        }

        private static string NormalizeSearch(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            string searchTerm = value.Trim();
            return searchTerm.Length > 100 ? searchTerm.Substring(0, 100) : searchTerm;
        }

        private static int ParseCategoryId(string value)
        {
            int categoryId;
            return int.TryParse(value, out categoryId) && categoryId > 0 ? categoryId : 0;
        }

        private void ShowMessage(string message)
        {
            MessageLiteral.Text = message;
            MessagePanel.Visible = true;
        }
    }
}
