<%@ Page Title="Manage Books" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Books.aspx.cs" Inherits="BookNest.Admin.Books" %>
<%@ Import Namespace="BookNest.Security" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="bn-admin-page" aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">Manage Books</h1>
            <p class="page-banner-sub">Add, edit, archive, and restore books in the BookNest catalog.</p>
        </section>

        <div class="d-flex flex-wrap gap-2 section-space">
            <a class="btn btn-outline-primary" runat="server" href="~/Admin">Dashboard</a>
            <a class="btn btn-accent" runat="server" href="~/Admin/Books">Manage Books</a>
            <a class="btn btn-outline-primary" runat="server" href="~/Admin/Categories">Manage Categories</a>
        </div>

        <asp:Panel ID="MessagePanel" runat="server" Visible="false" CssClass="alert mt-4" role="alert">
            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
        </asp:Panel>

        <div class="row g-4 section-space">
            <div class="col-12 col-xl-5">
                <div class="card contact-card">
                    <div class="card-body p-4">
                        <h2 class="contact-card-title">
                            <asp:Label ID="FormTitleLabel" runat="server" Text="Add Book"></asp:Label>
                        </h2>

                        <asp:HiddenField ID="BookIdField" runat="server" />

                        <div class="mb-3">
                            <asp:Label ID="TitleLabel" runat="server" AssociatedControlID="TitleBox" CssClass="form-label">Title</asp:Label>
                            <asp:TextBox ID="TitleBox" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="TitleRequiredValidator" runat="server"
                                ControlToValidate="TitleBox" CssClass="text-danger small"
                                ErrorMessage="Please enter a book title." Display="Dynamic" SetFocusOnError="true">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="AuthorLabel" runat="server" AssociatedControlID="AuthorBox" CssClass="form-label">Author</asp:Label>
                            <asp:TextBox ID="AuthorBox" runat="server" CssClass="form-control" MaxLength="150"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="AuthorRequiredValidator" runat="server"
                                ControlToValidate="AuthorBox" CssClass="text-danger small"
                                ErrorMessage="Please enter the author." Display="Dynamic" SetFocusOnError="true">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="CategoryLabel" runat="server" AssociatedControlID="CategoryDropDown" CssClass="form-label">Category</asp:Label>
                            <asp:DropDownList ID="CategoryDropDown" runat="server" CssClass="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="CategoryRequiredValidator" runat="server"
                                ControlToValidate="CategoryDropDown" CssClass="text-danger small"
                                ErrorMessage="Please choose a category." InitialValue="" Display="Dynamic" SetFocusOnError="true">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="row g-3 mb-3">
                            <div class="col-12 col-sm-6">
                                <asp:Label ID="PriceLabel" runat="server" AssociatedControlID="PriceBox" CssClass="form-label">Price</asp:Label>
                                <asp:TextBox ID="PriceBox" runat="server" CssClass="form-control" MaxLength="11"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="PriceRequiredValidator" runat="server"
                                    ControlToValidate="PriceBox" CssClass="text-danger small"
                                    ErrorMessage="Please enter a price." Display="Dynamic" SetFocusOnError="true">
                                </asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="PriceRangeValidator" runat="server"
                                    ControlToValidate="PriceBox" CssClass="text-danger small"
                                    ErrorMessage="Price must be between 0 and 99,999,999.99." Display="Dynamic"
                                    Type="Double" MinimumValue="0" MaximumValue="99999999.99" SetFocusOnError="true">
                                </asp:RangeValidator>
                            </div>

                            <div class="col-12 col-sm-6">
                                <asp:Label ID="StockLabel" runat="server" AssociatedControlID="StockBox" CssClass="form-label">Stock quantity</asp:Label>
                                <asp:TextBox ID="StockBox" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="StockRequiredValidator" runat="server"
                                    ControlToValidate="StockBox" CssClass="text-danger small"
                                    ErrorMessage="Please enter a stock quantity." Display="Dynamic" SetFocusOnError="true">
                                </asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="StockRangeValidator" runat="server"
                                    ControlToValidate="StockBox" CssClass="text-danger small"
                                    ErrorMessage="Stock must be a whole number from 0 to 2,147,483,647." Display="Dynamic"
                                    Type="Integer" MinimumValue="0" MaximumValue="2147483647" SetFocusOnError="true">
                                </asp:RangeValidator>
                            </div>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="DescriptionLabel" runat="server" AssociatedControlID="DescriptionBox" CssClass="form-label">Description <span class="text-muted">(optional)</span></asp:Label>
                            <asp:TextBox ID="DescriptionBox" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <span class="form-label d-block">Book cover</span>
                            <asp:Image ID="CoverPreviewImage" runat="server"
                                ImageUrl="~/Content/Images/book-placeholder.svg"
                                AlternateText="Book cover preview" CssClass="admin-cover-preview" />
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="CoverFileLabel" runat="server" AssociatedControlID="CoverFileUpload" CssClass="form-label">
                                Upload cover image <span class="text-muted">(JPG, PNG, or WebP, max 2 MB)</span>
                            </asp:Label>
                            <asp:FileUpload ID="CoverFileUpload" runat="server" CssClass="form-control"
                                accept=".jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp" />
                            <div class="form-text">Uploading a new image replaces the current cover.</div>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="ImageUrlLabel" runat="server" AssociatedControlID="ImageUrlBox" CssClass="form-label">Image URL <span class="text-muted">(optional)</span></asp:Label>
                            <asp:TextBox ID="ImageUrlBox" runat="server" CssClass="form-control" MaxLength="500"></asp:TextBox>
                            <div class="form-text">Upload an image above or enter an external image URL. An upload takes priority.</div>
                        </div>

                        <asp:Panel ID="RemoveCoverPanel" runat="server" CssClass="form-check mb-3" Visible="false">
                            <asp:CheckBox ID="RemoveCoverCheck" runat="server" CssClass="form-check-input" />
                            <asp:Label ID="RemoveCoverLabel" runat="server" AssociatedControlID="RemoveCoverCheck" CssClass="form-check-label">
                                Remove current cover
                            </asp:Label>
                        </asp:Panel>

                        <asp:ValidationSummary ID="BookValidationSummary" runat="server"
                            CssClass="alert alert-danger" HeaderText="Please correct the following:"
                            DisplayMode="BulletList" />

                        <asp:Button ID="SaveButton" runat="server" Text="Add Book" CssClass="btn btn-accent" OnClick="SaveButton_Click" />
                        <asp:Button ID="CancelButton" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary ms-2"
                            CausesValidation="false" Visible="false" OnClick="CancelButton_Click" />
                    </div>
                </div>
            </div>

            <div class="col-12 col-xl-7">
                <div class="card contact-card">
                    <div class="card-body p-4">
                        <h2 class="contact-card-title">Existing Books</h2>

                        <div class="table-responsive">
                            <asp:GridView ID="BooksGrid" runat="server" AutoGenerateColumns="false"
                                DataKeyNames="BookID" GridLines="None"
                                CssClass="table table-striped table-hover align-middle mb-0"
                                EmptyDataText="No books have been added yet."
                                OnRowCommand="BooksGrid_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cover" ItemStyle-CssClass="admin-cover-cell">
                                        <ItemTemplate>
                                            <asp:Image ID="CoverImage" runat="server"
                                                ImageUrl='<%# GetCoverUrl(Eval("ImageURL")) %>'
                                                AlternateText='<%# Eval("Title", "Cover for {0}") %>'
                                                CssClass="admin-cover-thumb" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BookID" HeaderText="ID" />
                                    <asp:BoundField DataField="Title" HeaderText="Title" />
                                    <asp:BoundField DataField="Author" HeaderText="Author" />
                                    <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                                    <asp:BoundField DataField="StockQuantity" HeaderText="Stock" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge bg-success" : "badge bg-secondary" %>'>
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Archived" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <div class="d-flex flex-wrap gap-1">
                                                <asp:LinkButton ID="EditButton" runat="server" Text="Edit"
                                                    CommandName="EditBook" CommandArgument='<%# Eval("BookID") %>'
                                                    CausesValidation="false" CssClass="btn btn-sm btn-outline-primary" />
                                                <asp:LinkButton ID="ArchiveButton" runat="server"
                                                    Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Archive" : "Restore" %>'
                                                    CommandName="ToggleBook" CommandArgument='<%# Eval("BookID") %>'
                                                    CausesValidation="false" CssClass="btn btn-sm btn-outline-secondary"
                                                    OnClientClick="return confirm('Change the availability of this book?');" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </main>

    <script>
        (function () {
            var fileInput = document.getElementById('<%= CoverFileUpload.ClientID %>');
            var urlInput = document.getElementById('<%= ImageUrlBox.ClientID %>');
            var preview = document.getElementById('<%= CoverPreviewImage.ClientID %>');
            var removeCheckbox = document.getElementById('<%= RemoveCoverCheck.ClientID %>');
            var placeholder = '<%= ResolveUrl("~/Content/Images/book-placeholder.svg") %>';
            var maxBytes = <%= BookCoverStorage.MaxFileSizeBytes %>;

            function resolveSource(source) {
                if (!source) {
                    return placeholder;
                }

                source = source.trim();
                if (source.indexOf('~/') === 0) {
                    return '<%= ResolveUrl("~/") %>' + source.substring(2);
                }

                return source;
            }

            function showPreview(source) {
                preview.src = resolveSource(source);
            }

            function showPlaceholder() {
                preview.src = placeholder;
            }

            preview.addEventListener('error', showPlaceholder);

            if (fileInput) {
                fileInput.addEventListener('change', function () {
                    if (!this.files || !this.files[0]) {
                        showPreview(urlInput.value);
                        return;
                    }

                    var file = this.files[0];
                    if (!/\.(jpe?g|png|webp)$/i.test(file.name)) {
                        alert('Please choose a JPG, PNG, or WebP image.');
                        this.value = '';
                        showPreview(urlInput.value);
                        return;
                    }

                    if (file.size > maxBytes) {
                        alert('The image is too large. The maximum size is 2 MB.');
                        this.value = '';
                        showPreview(urlInput.value);
                        return;
                    }

                    if (removeCheckbox) {
                        removeCheckbox.checked = false;
                    }

                    var reader = new FileReader();
                    reader.onload = function (event) {
                        preview.src = event.target.result;
                    };
                    reader.readAsDataURL(file);
                });
            }

            if (urlInput) {
                urlInput.addEventListener('input', function () {
                    if (removeCheckbox) {
                        removeCheckbox.checked = false;
                    }

                    showPreview(this.value);
                });
            }

            if (removeCheckbox) {
                removeCheckbox.addEventListener('change', function () {
                    if (this.checked) {
                        showPlaceholder();
                    } else {
                        showPreview(urlInput.value);
                    }
                });
            }
        })();
    </script>
</asp:Content>
