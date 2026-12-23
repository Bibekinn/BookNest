using System;
using System.Collections.Generic;
using System.Web.UI;
using BookNest.Data;

namespace BookNest
{
    public partial class _Default : StorefrontPage
    {
        private const int FeaturedBookCount = 8;

        private readonly BookRepository _bookRepository = new BookRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindHomepage();
            }
        }

        private void BindHomepage()
        {
            List<Category> categories;
            try
            {
                categories = _categoryRepository.GetAll();
            }
            catch (Exception)
            {
                categories = new List<Category>();
                ShowHomeMessage("We could not load book categories right now. Please try again later.");
            }

            CategoriesRepeater.DataSource = categories;
            CategoriesRepeater.DataBind();
            CategoriesEmptyPanel.Visible = categories.Count == 0;

            List<Book> books;
            try
            {
                books = _bookRepository.GetFeatured(FeaturedBookCount);
            }
            catch (Exception)
            {
                books = new List<Book>();
                ShowHomeMessage("We could not load featured books right now. Please try again later.");
            }

            FeaturedBooksRepeater.DataSource = books;
            FeaturedBooksRepeater.DataBind();
            FeaturedBooksEmptyPanel.Visible = books.Count == 0;
        }

        private void ShowHomeMessage(string message)
        {
            HomeMessageLiteral.Text = message;
            HomeMessagePanel.Visible = true;
        }
    }
}
