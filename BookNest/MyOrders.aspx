
<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="BookNest.MyOrders" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4 bn-my-orders">

        <h2>My Orders</h2>
        <p>View your order history and track your purchases.</p>

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3" />

        <asp:GridView ID="gvOrders"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered"
            EmptyDataText="You have not placed any orders yet.">

            <Columns>

                <asp:BoundField
                    DataField="OrderID"
                    HeaderText="Order ID" />

                <asp:BoundField
                    DataField="OrderDate"
                    HeaderText="Order Date"
                    DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />

                <asp:BoundField
                    DataField="TotalAmount"
                    HeaderText="Total"
                    DataFormatString="{0:C2}" />

                <asp:BoundField
                    DataField="OrderStatus"
                    HeaderText="Order Status" />

                <asp:BoundField
                    DataField="PaymentMethod"
                    HeaderText="Payment Method" />

                <asp:BoundField
                    DataField="PaymentStatus"
                    HeaderText="Payment Status" />

                <asp:HyperLinkField
                    HeaderText="Details"
                    Text="View Details"
                    DataNavigateUrlFields="OrderID"
                    DataNavigateUrlFormatString="OrderConfirmation.aspx?orderId={0}"
                    ControlStyle-CssClass="btn btn-sm btn-outline-secondary" />

                <asp:HyperLinkField
                    HeaderText="Tracking"
                    Text="Track Order"
                    DataNavigateUrlFields="OrderID"
                    DataNavigateUrlFormatString="OrderTracking.aspx?orderId={0}"
                    ControlStyle-CssClass="btn btn-sm btn-primary" />

            </Columns>

        </asp:GridView>

        <a runat="server"
           href="~/Books"
           class="btn btn-outline-secondary mt-3">
            Continue Shopping
        </a>

    </div>

</asp:Content>
