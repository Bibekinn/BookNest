
<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BookNest.Admin.AdminDashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main class="bn-admin-page bn-admin-dashboard" aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">Admin Dashboard</h1>
            <p class="page-banner-sub">
                Manage books, customers, orders, payments and feedback.
            </p>
        </section>

        <div class="d-flex flex-wrap gap-2 section-space">
            <a class="btn btn-accent" runat="server"
                href="~/Admin">Dashboard</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Books.aspx">Books</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Categories.aspx">Categories</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Users.aspx">Users</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Orders.aspx">Orders</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Payments.aspx">Payments</a>

            <a class="btn btn-outline-primary" runat="server"
                href="~/Admin/Feedback.aspx">Feedback</a>
        </div>

        <asp:Panel ID="ErrorPanel" runat="server"
            Visible="false"
            CssClass="alert alert-danger mt-4"
            role="alert">
            <asp:Label ID="ErrorLabel" runat="server" />
        </asp:Panel>

        <div class="row g-4 section-space">

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">Books</h2>

                        <p class="display-5 fw-bold mb-1"
                            style="color: var(--bn-primary);">
                            <asp:Label ID="BookCountLabel"
                                runat="server" Text="0" />
                        </p>

                        <p class="text-muted">
                            Books currently available in the catalog.
                        </p>

                        <a class="btn btn-accent" runat="server"
                            href="~/Admin/Books.aspx">
                            Manage Books
                        </a>

                    </div>
                </div>
            </div>

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">Categories</h2>

                        <p class="display-5 fw-bold mb-1"
                            style="color: var(--bn-primary);">
                            <asp:Label ID="CategoryCountLabel"
                                runat="server" Text="0" />
                        </p>

                        <p class="text-muted">
                            Book categories in the catalog.
                        </p>

                        <a class="btn btn-accent" runat="server"
                            href="~/Admin/Categories.aspx">
                            Manage Categories
                        </a>

                    </div>
                </div>
            </div>

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">Customer Management</h2>

                        <p class="text-muted">
                            View and update registered customer accounts.
                        </p>

                        <a class="btn btn-outline-primary" runat="server"
                            href="~/Admin/Users.aspx">
                            Manage Users
                        </a>

                    </div>
                </div>
            </div>

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">Orders</h2>

                        <p class="text-muted">
                            View orders and update delivery statuses.
                        </p>

                        <a class="btn btn-outline-primary" runat="server"
                            href="~/Admin/Orders.aspx">
                            Manage Orders
                        </a>

                    </div>
                </div>
            </div>

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">COD Payments</h2>

                        <p class="text-muted">
                            Review Cash on Delivery payments and mark
                            delivered orders as paid.
                        </p>

                        <a class="btn btn-outline-primary" runat="server"
                            href="~/Admin/Payments.aspx">
                            Manage Payments
                        </a>

                    </div>
                </div>
            </div>

            <div class="col-12 col-md-6">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">Feedback</h2>

                        <p class="text-muted">
                            Read customer feedback and manage unread messages.
                        </p>

                        <a class="btn btn-outline-primary" runat="server"
                            href="~/Admin/Feedback.aspx">
                            View Feedback
                        </a>

                    </div>
                </div>
            </div>

        </div>

    </main>

</asp:Content>
