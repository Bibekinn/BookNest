
<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BookNest.Cart" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-cart-page">

        <section class="bn-cart-heading">

            <span class="bn-cart-eyebrow">
                YOUR BOOKNEST BAG
            </span>

            <h1>My Shopping Cart<span>.</span></h1>

            <p>
                Your next great reads are almost yours.
                Review your books before checkout.
            </p>

        </section>

        <asp:Label
            ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="bn-cart-message d-block mb-4"
            role="status" />

        <div class="row g-4 align-items-start">

            <div class="col-12 col-lg-8">

                <section class="bn-cart-card">

                    <div class="bn-cart-card-heading">

                        <h2>Your books</h2>

                        <a runat="server"
                           href="~/Books"
                           class="bn-cart-continue">
                            Continue shopping &rarr;
                        </a>

                    </div>

                    <div class="bn-cart-table-scroll">

                        <asp:GridView
                            ID="gvCart"
                            runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="CartItemID"
                            CssClass="table bn-cart-table"
                            GridLines="None"
                            EmptyDataText="Your shopping cart is empty."
                            OnRowCommand="gvCart_RowCommand">

                            <Columns>

                                <asp:TemplateField HeaderText="Book">

                                    <ItemTemplate>

                                        <div class="bn-cart-book-title">
                                            <%#: Eval("Title") %>
                                        </div>

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:BoundField
                                    DataField="Price"
                                    HeaderText="Price"
                                    DataFormatString="{0:C}"
                                    HtmlEncode="true" />

                                <asp:TemplateField HeaderText="Quantity">

                                    <ItemTemplate>

                                        <asp:TextBox
                                            ID="txtQuantity"
                                            runat="server"
                                            Text='<%# Eval("Quantity") %>'
                                            TextMode="Number"
                                            CssClass="form-control bn-cart-quantity" />

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:BoundField
                                    DataField="Subtotal"
                                    HeaderText="Subtotal"
                                    DataFormatString="{0:C}"
                                    HtmlEncode="true" />

                                <asp:TemplateField HeaderText="Actions">

                                    <ItemTemplate>

                                        <div class="bn-cart-actions">

                                            <asp:Button
                                                ID="btnUpdate"
                                                runat="server"
                                                Text="Update"
                                                CssClass="btn bn-cart-update"
                                                CommandName="UpdateQuantity"
                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                CausesValidation="false" />

                                            <asp:Button
                                                ID="btnRemove"
                                                runat="server"
                                                Text="Remove"
                                                CssClass="btn bn-cart-remove"
                                                CommandName="RemoveItem"
                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Remove this book from your cart?');" />

                                        </div>

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                    <div class="bn-cart-card-footer">

                        <a runat="server"
                           href="~/Books">
                            &larr; Browse more books
                        </a>

                    </div>

                </section>

            </div>

            <div class="col-12 col-lg-4">

                <aside class="bn-cart-summary">

                    <span class="bn-cart-summary-eyebrow">
                        YOUR ORDER
                    </span>

                    <h2>Order Summary</h2>

                    <p class="bn-cart-summary-desc">
                        Ready for your next chapter?
                    </p>

                    <div class="bn-cart-summary-divider"></div>

                    <div class="bn-cart-summary-row">

                        <span>Items total</span>

                        <asp:Label
                            ID="lblTotal"
                            runat="server"
                            Text="$0.00"
                            CssClass="bn-cart-total" />

                    </div>

                    <div class="bn-cart-summary-note">
                        Delivery details and the final order
                        amount will be confirmed at checkout.
                    </div>

                    <a runat="server"
                       href="~/Checkout"
                       class="bn-cart-checkout">

                        Proceed to Checkout

                        <span aria-hidden="true">
                            &rarr;
                        </span>

                    </a>

                    <a runat="server"
                       href="~/Books"
                       class="bn-cart-summary-back">
                        Continue Shopping
                    </a>

                    <div class="bn-cart-payment-note">

                        <svg viewBox="0 0 24 24"
                             width="18"
                             height="18"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.7"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <rect x="4"
                                  y="10"
                                  width="16"
                                  height="11"
                                  rx="2" />

                            <path d="M8 10V7a4 4 0 0 1 8 0v3" />

                        </svg>

                        <span>Cash on Delivery available</span>

                    </div>

                </aside>

            </div>

        </div>

    </main>

</asp:Content>
