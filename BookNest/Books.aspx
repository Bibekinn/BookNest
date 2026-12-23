
<%@ Page Title="Books" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Books.aspx.cs" Inherits="BookNest.Books" %>

<%@ Register Src="~/Controls/StoreBenefits.ascx"
    TagPrefix="bn"
    TagName="StoreBenefits" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-catalog-page">

        <!-- PAGE INTRO -->
        <section class="bn-catalog-intro"
                 aria-labelledby="booksTitle">

            <span class="bn-catalog-eyebrow">
                THE BOOKNEST COLLECTION
            </span>

            <h1 id="booksTitle">
                Find your next <em>favorite.</em>
            </h1>

            <p>
                Stories to discover, ideas to explore,
                and books worth keeping.
            </p>

        </section>

        <!-- SEARCH AND FILTERS -->
        <section class="bn-catalog-section"
                 aria-labelledby="filterTitle">

            <div class="bn-catalog-filters">

                <div class="bn-catalog-filter-heading">
                    <h2 id="filterTitle">Explore the collection</h2>
                    <p>Search for a title, author, or genre.</p>
                </div>

                <div class="row g-3 align-items-end">

                    <div class="col-12 col-lg-5">

                        <asp:Label ID="SearchLabel"
                            runat="server"
                            AssociatedControlID="SearchBox"
                            CssClass="form-label"
                            Text="Search books" />

                        <asp:TextBox ID="SearchBox"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Book title or author" />

                    </div>

                    <div class="col-12 col-sm-6 col-lg-4">

                        <asp:Label ID="CategoryLabel"
                            runat="server"
                            AssociatedControlID="CategoryFilter"
                            CssClass="form-label"
                            Text="Category" />

                        <asp:DropDownList
                            ID="CategoryFilter"
                            runat="server"
                            CssClass="form-select" />

                    </div>

                    <div class="col-12 col-sm-6 col-lg-3">

                        <div class="bn-catalog-filter-actions">

                            <asp:Button
                                ID="FilterButton"
                                runat="server"
                                Text="Search Books"
                                CssClass="btn bn-catalog-search-btn"
                                OnClick="FilterButton_Click" />

                            <asp:HyperLink
                                ID="ClearFiltersLink"
                                runat="server"
                                CssClass="bn-catalog-clear"
                                NavigateUrl="~/Books"
                                Text="Clear" />

                        </div>

                    </div>

                </div>

            </div>

            <!-- RESULTS -->
            <div class="bn-catalog-results-bar">

                <div>
                    <span class="bn-catalog-small-label">
                        AVAILABLE BOOKS
                    </span>

                    <p class="bn-catalog-results"
                       aria-live="polite">

                        <asp:Literal
                            ID="ResultsSummaryLiteral"
                            runat="server"
                            Mode="Encode" />

                    </p>
                </div>

            </div>

            <!-- ERROR MESSAGE -->
            <asp:Panel ID="MessagePanel"
                runat="server"
                CssClass="alert alert-danger mb-4"
                Visible="false">

                <asp:Literal ID="MessageLiteral"
                    runat="server"
                    Mode="Encode" />

            </asp:Panel>

            <!-- BOOK GRID -->
            <div class="row g-3 g-lg-4 bn-catalog-grid">

                <asp:Repeater ID="BooksRepeater"
                    runat="server">

                    <ItemTemplate>

                        <div class="col-6 col-md-4 col-lg-3">

                            <article class="bn-catalog-book">

                                <!-- COVER -->
                                <a class="bn-catalog-cover"
                                   href='<%# GetBookDetailsUrl(Eval("BookID")) %>'
                                   aria-label='<%#: Eval("Title", "View details for {0}") %>'>

                                    <img
                                        src='<%#: GetCoverUrl(Eval("ImageURL")) %>'
                                        alt='<%#: Eval("Title", "Cover for {0}") %>'
                                        loading="lazy"
                                        onerror='this.onerror=null;this.src="<%# ResolveUrl("~/Content/Images/book-placeholder.svg") %>";' />

                                </a>

                                <!-- INFORMATION -->
                                <div class="bn-catalog-book-body">

                                    <a class="bn-catalog-category"
                                       href='<%# GetCategoryUrl(Eval("CategoryID")) %>'>

                                        <%#: Eval("CategoryName") %>

                                    </a>

                                    <h3 class="bn-catalog-book-title">

                                        <a href='<%# GetBookDetailsUrl(Eval("BookID")) %>'>

                                            <%#: Eval("Title") %>

                                        </a>

                                    </h3>

                                    <p class="bn-catalog-author">
                                        by <%#: Eval("Author") %>
                                    </p>

                                    <p class="bn-catalog-description">
                                        <%#: GetSummary(Eval("Description")) %>
                                    </p>

                                    <div class="bn-catalog-book-footer">

                                        <div class="bn-catalog-price-row">

                                            <span class="bn-catalog-price">
                                                <%#: GetPrice(Eval("Price")) %>
                                            </span>

                                            <span class='<%# GetStockCssClass(Eval("StockQuantity")) %>'>
                                                <%#: GetStockLabel(Eval("StockQuantity")) %>
                                            </span>

                                        </div>

                                        <a class="bn-catalog-view-btn"
                                           href='<%# GetBookDetailsUrl(Eval("BookID")) %>'>

                                            View Book

                                            <span aria-hidden="true">
                                                &rarr;
                                            </span>

                                        </a>

                                    </div>

                                </div>

                            </article>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>

            <!-- NO RESULTS -->
            <asp:Panel ID="EmptyStatePanel"
                runat="server"
                CssClass="bn-catalog-empty"
                Visible="false">

                <div class="bn-catalog-empty-icon"
                     aria-hidden="true">
                    &#9783;
                </div>

                <h2>No books found.</h2>

                <p>
                    <asp:Literal
                        ID="EmptyStateMessageLiteral"
                        runat="server"
                        Mode="Encode" />
                </p>

                <a runat="server"
                   href="~/Books"
                   class="bn-catalog-empty-action">

                    Browse all books

                </a>

            </asp:Panel>

        </section>

        <!-- REUSABLE USER CONTROL -->
        <bn:StoreBenefits ID="CatalogStoreBenefits"
            runat="server" />

    </main>

</asp:Content>
