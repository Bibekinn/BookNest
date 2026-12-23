
<%@ Page Title="Book Reviews" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookReviews.aspx.cs" Inherits="BookNest.BookReviews" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4">

        <h2>Book Reviews & Ratings</h2>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <asp:Panel ID="pnlBook" runat="server"
            Visible="false">

            <h3>
                <asp:Literal ID="litBookTitle"
                    runat="server" Mode="Encode" />
            </h3>

            <p>
                <strong>Average Rating:</strong>
                <asp:Label ID="lblAverageRating"
                    runat="server" />

                <span class="text-muted">
                    (<asp:Label ID="lblReviewCount"
                        runat="server" /> reviews)
                </span>
            </p>

            <asp:HyperLink ID="lnkBookDetails"
                runat="server"
                CssClass="btn btn-outline-secondary mb-4"
                Text="Back to Book Details" />

            <asp:Panel ID="pnlReviewForm"
                runat="server"
                Visible="false">

                <div class="card mb-4">
                    <div class="card-body">

                        <h4>Write Your Review</h4>

                        <div class="mb-3">

                            <asp:Label ID="lblRating"
                                runat="server"
                                AssociatedControlID="ddlRating"
                                CssClass="form-label">
                                Your Rating
                            </asp:Label>

                            <asp:DropDownList ID="ddlRating"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="5"
                                    Text="★★★★★ - Excellent" />

                                <asp:ListItem Value="4"
                                    Text="★★★★ - Very Good" />

                                <asp:ListItem Value="3"
                                    Text="★★★ - Good" />

                                <asp:ListItem Value="2"
                                    Text="★★ - Fair" />

                                <asp:ListItem Value="1"
                                    Text="★ - Poor" />

                            </asp:DropDownList>

                        </div>

                        <div class="mb-3">

                            <asp:Label ID="lblComment"
                                runat="server"
                                AssociatedControlID="txtComment"
                                CssClass="form-label">
                                Your Review
                            </asp:Label>

                            <asp:TextBox ID="txtComment"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="4"
                                MaxLength="500"
                                CssClass="form-control" />

                            <asp:RequiredFieldValidator
                                ID="rfvComment"
                                runat="server"
                                ControlToValidate="txtComment"
                                ValidationGroup="Review"
                                ErrorMessage="Please write your review."
                                CssClass="text-danger small"
                                Display="Dynamic" />

                        </div>

                        <asp:Button ID="btnSubmitReview"
                            runat="server"
                            Text="Submit Review"
                            CssClass="btn btn-primary"
                            ValidationGroup="Review"
                            OnClick="btnSubmitReview_Click" />

                    </div>
                </div>

            </asp:Panel>

            <asp:Panel ID="pnlLoginMessage"
                runat="server"
                Visible="false"
                CssClass="alert alert-info">

                Please log in with a customer account
                to write a review.

                <asp:HyperLink ID="lnkLogin"
                    runat="server"
                    Text="Log In" />

            </asp:Panel>

            <h4>Customer Reviews</h4>

            <asp:GridView ID="gvReviews"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered"
                EmptyDataText="No reviews yet. Be the first to review this book.">

                <Columns>

                    <asp:BoundField
                        DataField="FullName"
                        HeaderText="Customer"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="Rating"
                        HeaderText="Rating" />

                    <asp:BoundField
                        DataField="Comment"
                        HeaderText="Review"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="ReviewDate"
                        HeaderText="Date"
                        DataFormatString="{0:MMM dd, yyyy}" />

                </Columns>

            </asp:GridView>

        </asp:Panel>

    </div>

</asp:Content>
