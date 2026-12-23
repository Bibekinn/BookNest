<%@ Page Title="Book Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookDetails.aspx.cs" Inherits="BookNest.BookDetails" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-details-page">

        <!-- BOOK NOT FOUND -->
        <asp:Panel ID="NotFoundPanel"
            runat="server"
            CssClass="bn-details-notfound"
            Visible="false">

            <h1>
                <asp:Literal ID="NotFoundTitleLiteral"
                    runat="server" Mode="Encode" />
            </h1>

            <p>
                <asp:Literal ID="NotFoundMessageLiteral"
                    runat="server" Mode="Encode" />
            </p>

            <a runat="server"
               href="~/Books"
               class="btn bn-details-primary">
                Browse all books
            </a>

        </asp:Panel>

        <!-- BOOK DETAILS -->
        <asp:Panel ID="BookDetailPanel"
            runat="server"
            Visible="false">

            <!-- BREADCRUMB -->
            <nav aria-label="Breadcrumb"
                 class="bn-details-breadcrumb">

                <ol class="breadcrumb mb-0">

                    <li class="breadcrumb-item">
                        <a runat="server" href="~/">
                            Home
                        </a>
                    </li>

                    <li class="breadcrumb-item">
                        <a runat="server" href="~/Books">
                            Books
                        </a>
                    </li>

                    <li class="breadcrumb-item active"
                        aria-current="page">

                        <asp:Literal ID="BreadcrumbTitleLiteral"
                            runat="server"
                            Mode="Encode" />

                    </li>

                </ol>

            </nav>

            <section class="bn-details-main"
                     aria-labelledby="bookTitle">

                <div class="row g-4 g-lg-5 align-items-start">

                    <!-- LEFT: BOOK COVER -->
                    <div class="col-12 col-md-5 col-lg-5">

                        <div class="bn-details-cover-stage">

                            <asp:Image ID="CoverImage"
                                runat="server"
                                CssClass="bn-details-cover"
                                AlternateText="Book cover" />

                        </div>

                        <p class="bn-details-cover-note">
                            Discover your next favorite read.
                        </p>

                    </div>

                    <!-- RIGHT: BOOK INFORMATION -->
                    <div class="col-12 col-md-7 col-lg-7">

                        <div class="bn-details-information">

                            <span class="bn-details-eyebrow">
                                THE BOOKNEST COLLECTION
                            </span>

                            <!-- CATEGORY -->
                            <asp:HyperLink ID="CategoryLink"
                                runat="server"
                                CssClass="bn-details-category">

                                <asp:Literal ID="CategoryLiteral"
                                    runat="server"
                                    Mode="Encode" />

                            </asp:HyperLink>

                            <!-- TITLE -->
                            <h1 id="bookTitle"
                                class="bn-details-title">

                                <asp:Literal ID="TitleLiteral"
                                    runat="server"
                                    Mode="Encode" />

                            </h1>

                            <!-- AUTHOR -->
                            <p class="bn-details-author">

                                By
                                <asp:Literal ID="AuthorLiteral"
                                    runat="server"
                                    Mode="Encode" />

                            </p>

                            <!-- RATING -->
                            <div class="bn-details-rating">

                                <span class="bn-details-rating-symbol"
                                      aria-hidden="true">
                                    &#9733;
                                </span>

                                <asp:Label ID="lblAverageRating"
                                    runat="server" />

                                <span class="bn-details-review-count">

                                    (<asp:Label ID="lblReviewCount"
                                        runat="server" /> reviews)

                                </span>

                            </div>

                            <div class="bn-details-divider"></div>

                            <!-- PRICE & STOCK -->
                            <div class="bn-details-price-row">

                                <span class="bn-details-price">

                                    <asp:Literal ID="PriceLiteral"
                                        runat="server"
                                        Mode="Encode" />

                                </span>

                                <span id="StockBadge"
                                    runat="server"
                                    class="stock-badge">

                                    <asp:Literal ID="StockLiteral"
                                        runat="server"
                                        Mode="Encode" />

                                </span>

                            </div>

                            <!-- DESCRIPTION -->
                            <div class="bn-details-description">

                                <h2>About this book</h2>

                                <div class="bn-details-description-text">

                                    <asp:Literal ID="DescriptionLiteral"
                                        runat="server"
                                        Mode="Encode" />

                                </div>

                            </div>

                            <!-- PURCHASE AREA -->
                            <div class="bn-details-purchase">

                                <asp:Label
                                    ID="QuantityLabel"
                                    runat="server"
                                    AssociatedControlID="txtQuantity"
                                    CssClass="bn-details-field-label"
                                    Text="Quantity" />

                                <div class="bn-details-quantity-row">

                                    <asp:TextBox ID="txtQuantity"
                                        runat="server"
                                        TextMode="Number"
                                        Text="1"
                                        CssClass="form-control bn-details-quantity"
                                        min="1"
                                        step="1" />

                                    <asp:Label ID="lblQuantityHint"
                                        runat="server"
                                        CssClass="bn-details-stock-hint" />

                                </div>

                                <!-- ADD TO CART -->
                                <asp:Button ID="btnAddToCart"
                                    runat="server"
                                    Text="Add to Cart"
                                    CssClass="btn bn-details-primary bn-details-cart-btn"
                                    OnClick="btnAddToCart_Click"
                                    CausesValidation="false" />

                                <asp:Label ID="lblCartMessage"
                                    runat="server"
                                    EnableViewState="false"
                                    CssClass="d-block mt-3" />

                                <!-- OTHER ACTIONS -->
                                <div class="bn-details-secondary-actions">

                                    <asp:HyperLink ID="lnkWriteReview"
                                        runat="server"
                                        CssClass="bn-details-secondary-link"
                                        Text="Write a Review" />

                                    <asp:HyperLink ID="CategoryBrowseLink"
                                        runat="server"
                                        CssClass="bn-details-secondary-link"
                                        Text="More in this category" />

                                    <a runat="server"
                                       href="~/Books"
                                       class="bn-details-secondary-link">
                                        Browse more books
                                    </a>

                                </div>

                            </div>

                        </div>

                    </div>

                </div>

            </section>

            <!-- CUSTOMER REVIEWS -->
            <section class="bn-details-reviews"
                     aria-labelledby="reviewsTitle">

                <div class="bn-details-reviews-header">

                    <div>

                        <span class="bn-details-eyebrow">
                            WHAT READERS THINK
                        </span>

                        <h2 id="reviewsTitle">
                            Customer Reviews
                        </h2>

                        <p>
                            See what other readers have to say.
                        </p>

                    </div>

                    <asp:HyperLink ID="lnkViewAllReviews"
                        runat="server"
                        CssClass="btn bn-details-outline-btn"
                        Text="View All Reviews" />

                </div>

                <asp:Label ID="lblReviewsMessage"
                    runat="server"
                    CssClass="d-block mb-3" />

                <div class="bn-details-reviews-table">

                    <asp:GridView ID="gvBookReviews"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered"
                        EmptyDataText="No reviews yet for this book.">

                        <Columns>

                            <asp:BoundField
                                DataField="FullName"
                                HeaderText="Customer"
                                HtmlEncode="true" />

                            <asp:TemplateField HeaderText="Rating">

                                <ItemTemplate>
                                    <%# GetRatingStars(
                                        Convert.ToInt32(Eval("Rating"))) %>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="Comment"
                                HeaderText="Review"
                                HtmlEncode="true" />

                            <asp:BoundField
                                DataField="ReviewDate"
                                HeaderText="Date"
                                DataFormatString="{0:MMM dd, yyyy}"
                                HtmlEncode="true" />

                        </Columns>

                    </asp:GridView>

                </div>

            </section>

        </asp:Panel>

    </main>

</asp:Content>
