<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BookNest._Default" %>

<%@ Register Src="~/Controls/StoreBenefits.ascx"
    TagPrefix="bn"
    TagName="StoreBenefits" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-home">

        <!-- PREMIUM HERO -->
        <section class="bn-home-hero"
                 aria-labelledby="heroTitle">

            <div class="bn-home-hero-copy">

                <span class="bn-home-eyebrow">
                    WELCOME TO BOOKNEST
                </span>

                <h1 id="heroTitle">
                    A little more
                    <em>reading.</em>
                    A lot more living.
                </h1>

                <p>
                    Discover stories worth staying up for.
                    Your next favourite book is just a page away.
                </p>

                <div class="bn-home-actions">

                    <a runat="server"
                       href="~/Books"
                       class="bn-home-primary-btn">
                        Explore Books
                        <span aria-hidden="true">&rarr;</span>
                    </a>

                    <a href="#featured"
                       class="bn-home-text-link">
                        See featured reads
                    </a>

                </div>

            </div>

            <!-- EDITORIAL READING PANEL -->
            <div class="bn-home-hero-art"
                 aria-label="Reading inspiration">

                <div class="bn-home-reading-card">

                    <span class="bn-reading-label">
                        A MOMENT TO YOURSELF
                    </span>

                    <div class="bn-reading-ornament"
                         aria-hidden="true">
                        &#10022;
                    </div>

                    <blockquote>
                        There is always time
                        for one more chapter.
                    </blockquote>

                    <div class="bn-reading-book-art"
                         aria-hidden="true">
                        <span class="bn-reading-book one"></span>
                        <span class="bn-reading-book two"></span>
                        <span class="bn-reading-book three"></span>
                    </div>

                    <span class="bn-reading-footer">
                        READ MORE. DISCOVER MORE.
                    </span>

                </div>

            </div>

        </section>

        <!-- DATABASE MESSAGE -->
        <asp:Panel ID="HomeMessagePanel"
            runat="server"
            CssClass="alert alert-danger mt-4"
            Visible="false">

            <asp:Literal ID="HomeMessageLiteral"
                runat="server"
                Mode="Encode" />

        </asp:Panel>

        <!-- CATEGORIES -->
        <section id="categories"
                 class="bn-home-section"
                 aria-labelledby="categoriesTitle">

            <div class="bn-home-section-head">

                <div>

                    <span class="bn-home-section-label">
                        FIND YOUR GENRE
                    </span>

                    <h2 id="categoriesTitle">
                        Explore the shelves.
                    </h2>

                    <p>
                        Every reader has a story to discover.
                    </p>

                </div>

                <a runat="server"
                   href="~/Books"
                   class="bn-home-section-link">
                    All Books &rarr;
                </a>

            </div>

            <div class="row g-3">

                <asp:Repeater ID="CategoriesRepeater"
                    runat="server">

                    <ItemTemplate>

                        <div class="col-6 col-md-4">

                            <a class="bn-home-category"
                               href='<%# GetCategoryUrl(Eval("CategoryID")) %>'>

                                <span class="bn-home-category-mark"
                                      aria-hidden="true">
                                    &#10022;
                                </span>

                                <h3>
                                    <%#: Eval("CategoryName") %>
                                </h3>

                                <p>
                                    <%#: GetCategoryDescription(Eval("Description")) %>
                                </p>

                                <span class="bn-home-category-link">
                                    Explore
                                    <span aria-hidden="true">&rarr;</span>
                                </span>

                            </a>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <asp:Panel ID="CategoriesEmptyPanel"
                    runat="server"
                    CssClass="col-12"
                    Visible="false">

                    <div class="empty-state">
                        <h3>No categories yet</h3>

                        <p class="mb-0">
                            Categories will appear once
                            they are added.
                        </p>
                    </div>

                </asp:Panel>

            </div>

        </section>

        <!-- FEATURED BOOKS -->
        <section id="featured"
                 class="bn-home-section bn-home-featured"
                 aria-labelledby="featuredTitle">

            <div class="bn-home-section-head">

                <div>

                    <span class="bn-home-section-label">
                        THE BOOKNEST EDIT
                    </span>

                    <h2 id="featuredTitle">
                        Books worth reading.
                    </h2>

                    <p>
                        Handpicked reads for your next chapter.
                    </p>

                </div>

                <a runat="server"
                   href="~/Books"
                   class="bn-home-section-link">
                    View All Books &rarr;
                </a>

            </div>

            <div class="row g-3 g-lg-4">

                <asp:Repeater ID="FeaturedBooksRepeater"
                    runat="server">

                    <ItemTemplate>

                        <div class="col-6 col-md-4 col-lg-3">

                            <article class="bn-home-book">

                                <a class="bn-home-book-image"
                                   href='<%# GetBookDetailsUrl(Eval("BookID")) %>'
                                   aria-label='<%#: Eval("Title", "View details for {0}") %>'>

                                    <img
                                        src='<%#: GetCoverUrl(Eval("ImageURL")) %>'
                                        alt='<%#: Eval("Title", "Cover for {0}") %>'
                                        loading="lazy"
                                        onerror='this.onerror=null;this.src="<%# ResolveUrl("~/Content/Images/book-placeholder.svg") %>";' />

                                </a>

                                <div class="bn-home-book-info">

                                    <span class="bn-home-book-category">
                                        <%#: Eval("CategoryName") %>
                                    </span>

                                    <h3 class="bn-home-book-title">

                                        <a href='<%# GetBookDetailsUrl(Eval("BookID")) %>'>
                                            <%#: Eval("Title") %>
                                        </a>

                                    </h3>

                                    <p class="bn-home-book-author">
                                        <%#: Eval("Author") %>
                                    </p>

                                    <div class="bn-home-book-bottom">

                                        <span class="bn-home-book-price">
                                            <%#: GetPrice(Eval("Price")) %>
                                        </span>

                                        <span class='<%# GetStockCssClass(Eval("StockQuantity")) %>'>
                                            <%#: GetStockLabel(Eval("StockQuantity")) %>
                                        </span>

                                    </div>

                                    <a class="bn-home-book-action"
                                       href='<%# GetBookDetailsUrl(Eval("BookID")) %>'>

                                        View Book
                                        <span aria-hidden="true">&rarr;</span>

                                    </a>

                                </div>

                            </article>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <asp:Panel ID="FeaturedBooksEmptyPanel"
                    runat="server"
                    CssClass="col-12"
                    Visible="false">

                    <div class="empty-state">
                        <h3>No books available yet</h3>

                        <p class="mb-0">
                            Featured books will appear here
                            once they are added.
                        </p>
                    </div>

                </asp:Panel>

            </div>

        </section>

        <!-- FINAL DISCOVERY SECTION -->
        <section class="bn-home-discover">

            <div>

                <span class="bn-home-discover-label">
                    YOUR NEXT CHAPTER
                </span>

                <h2>
                    A good book changes everything.
                </h2>

                <p>
                    Take your time, turn a page,
                    and find something wonderful.
                </p>

            </div>

            <a runat="server"
               href="~/Books"
               class="bn-home-discover-btn">
                Browse Collection
                <span aria-hidden="true">&rarr;</span>
            </a>

        </section>

    
        <bn:StoreBenefits ID="HomeStoreBenefits"
            runat="server" />

    </main>

</asp:Content>
