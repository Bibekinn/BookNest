<%@ Page Title="Manage Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="BookNest.Admin.Categories" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="bn-admin-page" aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">Manage Categories</h1>
            <p class="page-banner-sub">Add, edit, and remove the categories used by the BookNest catalog.</p>
        </section>

        <div class="d-flex flex-wrap gap-2 section-space">
            <a class="btn btn-outline-primary" runat="server" href="~/Admin">Dashboard</a>
            <a class="btn btn-outline-primary" runat="server" href="~/Admin/Books">Manage Books</a>
            <a class="btn btn-accent" runat="server" href="~/Admin/Categories">Manage Categories</a>
        </div>

        <asp:Panel ID="MessagePanel" runat="server" Visible="false" CssClass="alert mt-4" role="alert">
            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
        </asp:Panel>

        <div class="row g-4 section-space">
            <div class="col-12 col-lg-4">
                <div class="card contact-card">
                    <div class="card-body p-4">
                        <h2 class="contact-card-title">
                            <asp:Label ID="FormTitleLabel" runat="server" Text="Add Category"></asp:Label>
                        </h2>

                        <asp:HiddenField ID="CategoryIdField" runat="server" />

                        <div class="mb-3">
                            <asp:Label ID="CategoryNameLabel" runat="server" AssociatedControlID="CategoryNameBox" CssClass="form-label">Category name</asp:Label>
                            <asp:TextBox ID="CategoryNameBox" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CategoryNameRequiredValidator" runat="server"
                                ControlToValidate="CategoryNameBox" CssClass="text-danger small"
                                ErrorMessage="Please enter a category name." Display="Dynamic" SetFocusOnError="true">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="DescriptionLabel" runat="server" AssociatedControlID="DescriptionBox" CssClass="form-label">Description <span class="text-muted">(optional)</span></asp:Label>
                            <asp:TextBox ID="DescriptionBox" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" MaxLength="500"></asp:TextBox>
                        </div>

                        <asp:ValidationSummary ID="CategoryValidationSummary" runat="server"
                            CssClass="alert alert-danger" HeaderText="Please correct the following:"
                            DisplayMode="BulletList" />

                        <asp:Button ID="SaveButton" runat="server" Text="Add Category" CssClass="btn btn-accent" OnClick="SaveButton_Click" />
                        <asp:Button ID="CancelButton" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary ms-2"
                            CausesValidation="false" Visible="false" OnClick="CancelButton_Click" />
                    </div>
                </div>
            </div>

            <div class="col-12 col-lg-8">
                <div class="card contact-card">
                    <div class="card-body p-4">
                        <h2 class="contact-card-title">Existing Categories</h2>

                        <div class="table-responsive">
                            <asp:GridView ID="CategoriesGrid" runat="server" AutoGenerateColumns="false"
                                DataKeyNames="CategoryID" GridLines="None"
                                CssClass="table table-striped table-hover align-middle mb-0"
                                EmptyDataText="No categories have been added yet."
                                OnRowCommand="CategoriesGrid_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="CategoryID" HeaderText="ID" />
                                    <asp:BoundField DataField="CategoryName" HeaderText="Name" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <div class="d-flex flex-wrap gap-1">
                                                <asp:LinkButton ID="EditButton" runat="server" Text="Edit"
                                                    CommandName="EditCategory" CommandArgument='<%# Eval("CategoryID") %>'
                                                    CausesValidation="false" CssClass="btn btn-sm btn-outline-primary" />
                                                <asp:LinkButton ID="DeleteButton" runat="server" Text="Delete"
                                                    CommandName="DeleteCategory" CommandArgument='<%# Eval("CategoryID") %>'
                                                    CausesValidation="false" CssClass="btn btn-sm btn-outline-danger"
                                                    OnClientClick="return confirm('Delete this category?');" />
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
</asp:Content>
