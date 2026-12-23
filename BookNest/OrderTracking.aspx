
<%@ Page Title="Track Order" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderTracking.aspx.cs" Inherits="BookNest.OrderTracking" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4 bn-order-tracking">

        <h2>Track Your Order</h2>
        <p>Check the latest delivery status of your order.</p>

        <asp:Panel ID="pnlError" runat="server"
            Visible="false" CssClass="alert alert-warning">

            <asp:Label ID="lblError" runat="server" />

        </asp:Panel>

        <asp:Panel ID="pnlTracking" runat="server"
            Visible="false">

            <div class="card mb-4">
                <div class="card-body p-4">

                    <h4>
                        Order #
                        <asp:Label ID="lblOrderID"
                            runat="server" />
                    </h4>

                    <p>
                        <strong>Order Date:</strong>
                        <asp:Label ID="lblOrderDate"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Current Status:</strong>
                        <asp:Label ID="lblOrderStatus"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Order Total:</strong>
                        <asp:Label ID="lblTotal"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Payment Status:</strong>
                        <asp:Label ID="lblPaymentStatus"
                            runat="server" />
                    </p>

                    <hr />

                    <h4>Delivery Progress</h4>

                    <asp:Panel ID="pnlCancelled" runat="server"
                        Visible="false"
                        CssClass="alert alert-danger">

                        This order has been cancelled.

                    </asp:Panel>

                    <asp:Panel ID="pnlProgress" runat="server"
                        Visible="false">

                        <div class="mb-4">

                            <asp:Label ID="lblPending"
                                runat="server" />

                            <div class="form-text">
                                Your order has been received.
                            </div>

                        </div>

                        <div class="mb-4">

                            <asp:Label ID="lblOutForDelivery"
                                runat="server" />

                            <div class="form-text">
                                Your order is on its way.
                            </div>

                        </div>

                        <div class="mb-4">

                            <asp:Label ID="lblDelivered"
                                runat="server" />

                            <div class="form-text">
                                Your order has been delivered.
                            </div>

                        </div>

                    </asp:Panel>

                    <hr />

                    <h4>Delivery Information</h4>

                    <p>
                        <strong>Recipient:</strong>
                        <asp:Label ID="lblRecipient"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Phone:</strong>
                        <asp:Label ID="lblPhone"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Address:</strong>
                        <asp:Label ID="lblAddress"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Payment Method:</strong>
                        Cash on Delivery (COD)
                    </p>

                    <a runat="server"
                        href="~/MyOrders.aspx"
                        class="btn btn-outline-secondary">
                        Back to My Orders
                    </a>

                    <asp:HyperLink ID="lnkOrderDetails"
                        runat="server"
                        CssClass="btn btn-primary">
                        View Order Details
                    </asp:HyperLink>

                </div>
            </div>

        </asp:Panel>

    </div>

</asp:Content>
