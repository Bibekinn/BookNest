using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using BookNest.Data;
using BookNest.Security;

namespace BookNest.Admin
{
    public partial class Books : Page
    {
        private const decimal MaximumPrice = 99999999.99m;
        private const int MaximumStock = int.MaxValue;
        private const string DefaultCoverUrl = "~/Content/Images/book-placeholder.svg";

        private readonly BookRepository _bookRepository = new BookRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            if (Form != null)
            {
                Form.Enctype = "multipart/form-data";
            }

            if (!IsPostBack)
            {
                BindCategories();
                BindBooks();
            }
            else
            {
                RefreshRemoveCoverVisibility();
                UpdatePreviewFromForm();
            }
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this) || !Page.IsValid)
            {
                return;
            }

            string title = TitleBox.Text.Trim();
            string author = AuthorBox.Text.Trim();
            string description = DescriptionBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                ShowError("Please enter both a title and an author.");
                return;
            }

            if (title.Length > 200 || author.Length > 150)
            {
                ShowError("One or more fields are longer than allowed.");
                return;
            }

            int categoryId;
            if (!int.TryParse(CategoryDropDown.SelectedValue, out categoryId) || categoryId <= 0)
            {
                ShowError("Please choose a valid category.");
                return;
            }

            decimal price;
            if (!decimal.TryParse(PriceBox.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price))
            {
                ShowError("Please enter a valid price.");
                return;
            }

            if (price < 0 || price > MaximumPrice)
            {
                ShowError("Price must be between 0 and 99,999,999.99.");
                return;
            }

            if (decimal.Round(price, 2) != price)
            {
                ShowError("Price can have at most two decimal places.");
                return;
            }

            int stock;
            if (!int.TryParse(StockBox.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out stock))
            {
                ShowError("Please enter a valid whole-number stock quantity.");
                return;
            }

            if (stock < 0 || stock > MaximumStock)
            {
                ShowError("Stock quantity must be between 0 and 2,147,483,647.");
                return;
            }

            int bookId;
            bool isEdit = int.TryParse(BookIdField.Value, out bookId) && bookId > 0;

            Book existingBook = null;
            if (isEdit)
            {
                try
                {
                    existingBook = _bookRepository.GetById(bookId);
                }
                catch (Exception)
                {
                    ShowError("We could not load the selected book right now. Please try again.");
                    return;
                }

                if (existingBook == null)
                {
                    ShowError("The selected book could not be found. It may have been deleted.");
                    ResetForm();
                    BindBooks();
                    return;
                }
            }

            string imageUrl;
            string newlySavedImagePath = null;

            if (CoverFileUpload.HasFile)
            {
                string uploadError;
                if (!BookCoverStorage.TrySave(
                    CoverFileUpload.PostedFile,
                    Server.MapPath(BookCoverStorage.UploadFolder),
                    out newlySavedImagePath,
                    out uploadError))
                {
                    ShowError(uploadError);
                    return;
                }

                imageUrl = newlySavedImagePath;
            }
            else if (RemoveCoverPanel.Visible && RemoveCoverCheck.Checked)
            {
                imageUrl = string.Empty;
            }
            else
            {
                string normalizedImageUrl;
                if (!TryNormalizeImageUrl(ImageUrlBox.Text, out normalizedImageUrl))
                {
                    ShowError("Please enter a valid image URL, or upload a JPG, PNG, or WebP image.");
                    return;
                }

                imageUrl = normalizedImageUrl;
            }

            try
            {
                if (_categoryRepository.GetById(categoryId) == null)
                {
                    DeleteNewlyUploadedImage(newlySavedImagePath);
                    ShowError("The selected category no longer exists. Please choose another category.");
                    BindCategories();
                    return;
                }

                Book book = new Book
                {
                    BookID = bookId,
                    CategoryID = categoryId,
                    Title = title,
                    Author = author,
                    Description = description,
                    Price = price,
                    StockQuantity = stock,
                    ImageURL = imageUrl
                };

                if (isEdit)
                {
                    bool updated = _bookRepository.Update(book);
                    if (!updated)
                    {
                        DeleteNewlyUploadedImage(newlySavedImagePath);
                        ShowError("The selected book could not be found. It may have been deleted.");
                        ResetForm();
                        BindBooks();
                        return;
                    }

                    if (existingBook != null &&
                        !string.Equals(existingBook.ImageURL, imageUrl, StringComparison.OrdinalIgnoreCase))
                    {
                        TryDeleteUnusedCover(existingBook.ImageURL, bookId);
                    }

                    ShowSuccess("Book updated successfully.");
                }
                else
                {
                    _bookRepository.Create(book);
                    ShowSuccess("Book added successfully.");
                }

                ResetForm();
                BindCategories();
                BindBooks();
            }
            catch (SqlException ex)
            {
                DeleteNewlyUploadedImage(newlySavedImagePath);

                if (ex.Number == 547)
                {
                    ShowError("The selected category no longer exists. Please choose another category.");
                    BindCategories();
                }
                else if (ex.Number == 2628 || ex.Number == 8152)
                {
                    ShowError("One or more fields are too long for the database.");
                }
                else
                {
                    ShowError("We could not save the book right now. Please try again.");
                }
            }
            catch (Exception)
            {
                DeleteNewlyUploadedImage(newlySavedImagePath);
                ShowError("We could not save the book right now. Please try again.");
            }
        }

        protected void BooksGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            int bookId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out bookId) || bookId <= 0)
            {
                ShowError("The selected book is not valid.");
                return;
            }

            if (e.CommandName == "EditBook")
            {
                LoadBook(bookId);
            }
            else if (e.CommandName == "ToggleBook")
            {
                ToggleBook(bookId);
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

        private void LoadBook(int bookId)
        {
            try
            {
                Book book = _bookRepository.GetById(bookId);
                if (book == null)
                {
                    ShowError("The selected book could not be found. It may have been deleted.");
                    BindBooks();
                    return;
                }

                BookIdField.Value = book.BookID.ToString();
                TitleBox.Text = book.Title;
                AuthorBox.Text = book.Author;
                DescriptionBox.Text = book.Description;
                PriceBox.Text = book.Price.ToString("0.00", CultureInfo.CurrentCulture);
                StockBox.Text = book.StockQuantity.ToString(CultureInfo.CurrentCulture);
                ImageUrlBox.Text = book.ImageURL;
                CoverPreviewImage.ImageUrl = GetCoverUrl(book.ImageURL);
                RemoveCoverPanel.Visible = !string.IsNullOrWhiteSpace(book.ImageURL);
                RemoveCoverCheck.Checked = false;
                SelectCategory(book.CategoryID);

                FormTitleLabel.Text = "Edit Book";
                SaveButton.Text = "Update Book";
                CancelButton.Visible = true;
            }
            catch (Exception)
            {
                ShowError("We could not load the selected book right now. Please try again.");
            }
        }

        private void ToggleBook(int bookId)
        {
            try
            {
                Book book = _bookRepository.GetById(bookId);
                if (book == null)
                {
                    ShowError("The selected book could not be found.");
                    BindBooks();
                    return;
                }

                bool restore = !book.IsActive;
                if (!_bookRepository.SetActive(bookId, restore))
                {
                    ShowError("Could not update this book's availability.");
                    return;
                }

                // Archiving keeps the book row, image, reviews,
                // historical orders, and other foreign-key references.
                // Never call TryDeleteUnusedCover from this handler.
                ShowSuccess(restore
                    ? "Book restored successfully."
                    : "Book archived successfully.");

                if (BookIdField.Value == bookId.ToString())
                {
                    ResetForm();
                }

                BindBooks();
            }
            catch (Exception)
            {
                ShowError("Could not update this book's availability. Please try again.");
            }
        }

        private void BindCategories()
        {
            string selectedValue = CategoryDropDown.SelectedValue;

            try
            {
                List<Category> categories = _categoryRepository.GetAll();
                CategoryDropDown.Items.Clear();
                CategoryDropDown.Items.Add(new ListItem("Select a category", string.Empty));

                foreach (Category category in categories)
                {
                    CategoryDropDown.Items.Add(new ListItem(category.CategoryName, category.CategoryID.ToString()));
                }

                if (!string.IsNullOrEmpty(selectedValue))
                {
                    SelectCategory(selectedValue);
                }

                bool hasCategories = categories.Count > 0;
                CategoryDropDown.Enabled = hasCategories;
                SaveButton.Enabled = hasCategories;

                if (!hasCategories)
                {
                    ShowError("Add at least one category before adding books.");
                }
            }
            catch (Exception)
            {
                ShowError("We could not load categories right now. Please try again.");
            }
        }

        private void SelectCategory(int categoryId)
        {
            SelectCategory(categoryId.ToString());
        }

        private void SelectCategory(string categoryId)
        {
            ListItem item = CategoryDropDown.Items.FindByValue(categoryId);
            CategoryDropDown.ClearSelection();
            if (item != null)
            {
                item.Selected = true;
            }
            else
            {
                CategoryDropDown.SelectedIndex = 0;
            }
        }

        private void BindBooks()
        {
            try
            {
                BooksGrid.DataSource = _bookRepository.GetAll();
                BooksGrid.DataBind();
            }
            catch (Exception)
            {
                ShowError("We could not load books right now. Please try again.");
            }
        }

        private void ResetForm()
        {
            BookIdField.Value = string.Empty;
            TitleBox.Text = string.Empty;
            AuthorBox.Text = string.Empty;
            DescriptionBox.Text = string.Empty;
            PriceBox.Text = string.Empty;
            StockBox.Text = "0";
            ImageUrlBox.Text = string.Empty;
            CoverPreviewImage.ImageUrl = GetCoverUrl(null);
            RemoveCoverPanel.Visible = false;
            RemoveCoverCheck.Checked = false;
            FormTitleLabel.Text = "Add Book";
            SaveButton.Text = "Add Book";
            CancelButton.Visible = false;

            if (CategoryDropDown.Items.Count > 0)
            {
                CategoryDropDown.SelectedIndex = 0;
            }
        }

        protected string GetCoverUrl(object imageUrlValue)
        {
            string normalized;
            if (!TryNormalizeImageUrl(Convert.ToString(imageUrlValue), out normalized) ||
                string.IsNullOrWhiteSpace(normalized))
            {
                return ResolveUrl(DefaultCoverUrl);
            }

            if (normalized.StartsWith("~/", StringComparison.Ordinal))
            {
                return ResolveUrl(normalized);
            }

            return normalized;
        }

        private static bool TryNormalizeImageUrl(string imageUrl, out string normalized)
        {
            normalized = null;

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return true;
            }

            string value = imageUrl.Trim();
            if (value.Length > 500)
            {
                return false;
            }

            foreach (char character in value)
            {
                if (character == '\r' || character == '\n' || character == '\0')
                {
                    return false;
                }
            }

            if (value.StartsWith("~/", StringComparison.Ordinal) ||
                value.StartsWith("/", StringComparison.Ordinal))
            {
                normalized = value;
                return true;
            }

            Uri uri;
            if (Uri.TryCreate(value, UriKind.Absolute, out uri))
            {
                if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                {
                    normalized = value;
                    return true;
                }

                return false;
            }

            if (value.IndexOf(':') >= 0)
            {
                return false;
            }

            normalized = value;
            return true;
        }

        private void RefreshRemoveCoverVisibility()
        {
            int bookId;
            bool isEdit = int.TryParse(BookIdField.Value, out bookId) && bookId > 0;
            RemoveCoverPanel.Visible = isEdit && !string.IsNullOrWhiteSpace(ImageUrlBox.Text);
        }

        private void UpdatePreviewFromForm()
        {
            if (RemoveCoverPanel.Visible && RemoveCoverCheck.Checked)
            {
                CoverPreviewImage.ImageUrl = GetCoverUrl(null);
                return;
            }

            string normalized;
            CoverPreviewImage.ImageUrl = TryNormalizeImageUrl(ImageUrlBox.Text, out normalized)
                ? GetCoverUrl(normalized)
                : GetCoverUrl(null);
        }

        private void DeleteNewlyUploadedImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            BookCoverStorage.TryDelete(imagePath, Server.MapPath(BookCoverStorage.UploadFolder));
        }

        private void TryDeleteUnusedCover(string imagePath, int excludingBookId)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            try
            {
                if (_bookRepository.IsImagePathInUse(imagePath, excludingBookId))
                {
                    return;
                }

                BookCoverStorage.TryDelete(imagePath, Server.MapPath(BookCoverStorage.UploadFolder));
            }
            catch (Exception)
            {
                // Cover cleanup is best-effort; the book data was already saved.
            }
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
