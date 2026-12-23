
<%@ Page Title="Order Confirmation" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderConfirmation.aspx.cs" Inherits="BookNest.OrderConfirmation" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4 bn-order-confirmation">

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
            <h2>Order Not Found</h2>
            <asp:Label ID="lblError" runat="server" />
            <div class="mt-3">
                <a runat="server" href="~/Books"
                   class="btn btn-primary">
                    Browse Books
                </a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlOrder" runat="server" Visible="false">

            <h2>Order Placed Successfully!</h2>

            <p>
                Thank you for shopping with BookNest.
                Your order has been received.
            </p>

            <hr />

            <h4>Order Details</h4>

            <p>
                <strong>Order Number:</strong>
                <asp:Label ID="lblOrderID" runat="server" />
            </p>

            <p>
                <strong>Order Date:</strong>
                <asp:Label ID="lblOrderDate" runat="server" />
            </p>

            <p>
                <strong>Order Status:</strong>
                <asp:Label ID="lblOrderStatus" runat="server" />
            </p>

            <p>
                <strong>Delivery Address:</strong>
                <asp:Label ID="lblDeliveryAddress" runat="server" />
            </p>

            <hr />

            <h4>Purchased Books</h4>

            <asp:GridView ID="gvOrderItems" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered"
                EmptyDataText="No order items found.">

                <Columns>
                    <asp:BoundField DataField="Title"
                        HeaderText="Book Title" />

                    <asp:BoundField DataField="Quantity"
                        HeaderText="Quantity" />

                    <asp:BoundField DataField="UnitPrice"
                        HeaderText="Unit Price"
                        DataFormatString="{0:C}" />

                    <asp:BoundField DataField="Subtotal"
                        HeaderText="Subtotal"
                        DataFormatString="{0:C}" />
                </Columns>

            </asp:GridView>

            <h4>
                Total Amount:
                <asp:Label ID="lblTotal" runat="server" />
            </h4>

            <hr />

            <h4>Payment Information</h4>

            <p>
                <strong>Payment Method:</strong>
                <asp:Label ID="lblPaymentMethod" runat="server" />
            </p>

            <p>
                <strong>Payment Status:</strong>
                <asp:Label ID="lblPaymentStatus" runat="server" />
            </p>

            <p>
                Please pay the order amount when your books
                are delivered.
            </p>

            <a runat="server" href="~/Books"
               class="btn btn-primary mt-3">
                Continue Shopping
            </a>

        </asp:Panel>

    </div>

</asp:Content>
