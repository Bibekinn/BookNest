
<%@ Page Title="Manage COD Payments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Payments.aspx.cs" Inherits="BookNest.Admin.Payments" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4 bn-admin-management">

        <h2>Admin - COD Payment Management</h2>

        <p>
            Manage Cash on Delivery payments for customer orders.
            Only delivered orders can be marked as paid.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <asp:Panel ID="pnlPayments" runat="server">

            <asp:GridView ID="gvPayments"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="OrderID"
                CssClass="table table-bordered"
                EmptyDataText="No COD payments found."
                OnRowCommand="gvPayments_RowCommand"
                OnRowDataBound="gvPayments_RowDataBound">

                <Columns>

                    <asp:BoundField
                        DataField="OrderID"
                        HeaderText="Order #" />

                    <asp:BoundField
                        DataField="CustomerName"
                        HeaderText="Customer" />

                    <asp:BoundField
                        DataField="OrderDate"
                        HeaderText="Order Date"
                        DataFormatString="{0:MMM dd, yyyy}" />

                    <asp:BoundField
                        DataField="TotalAmount"
                        HeaderText="Amount"
                        DataFormatString="{0:C2}" />

                    <asp:BoundField
                        DataField="OrderStatus"
                        HeaderText="Order Status" />

                    <asp:BoundField
                        DataField="PaymentMethod"
                        HeaderText="Method" />

                    <asp:BoundField
                        DataField="PaymentStatus"
                        HeaderText="Payment Status" />

                    <asp:TemplateField HeaderText="Action">

                        <ItemTemplate>

                            <asp:Button ID="btnMarkPaid"
                                runat="server"
                                Text="Mark as Paid"
                                CssClass="btn btn-sm btn-primary"
                                CommandName="MarkPaid"
                                CommandArgument='<%# Container.DataItemIndex %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Confirm that cash has been collected for this order?');" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </asp:Panel>

        <a runat="server"
            href="~/Admin/Orders.aspx"
            class="btn btn-outline-secondary mt-3">
            Manage Orders
        </a>

    </div>

</asp:Content>
