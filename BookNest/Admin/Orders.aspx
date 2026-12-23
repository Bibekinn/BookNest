
<%@ Page Title="Manage Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="BookNest.Admin.Orders" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4 bn-admin-management">

        <h2>Admin - Order Management</h2>
        <p>View customer orders and manage delivery status.</p>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <asp:Panel ID="pnlOrders"
            runat="server">

            <asp:GridView ID="gvOrders"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="OrderID"
                CssClass="table table-bordered"
                EmptyDataText="No customer orders found."
                OnRowCommand="gvOrders_RowCommand"
                OnRowDataBound="gvOrders_RowDataBound">

                <Columns>

                    <asp:BoundField
                        DataField="OrderID"
                        HeaderText="Order #" />

                    <asp:BoundField
                        DataField="CustomerName"
                        HeaderText="Customer" />

                    <asp:BoundField
                        DataField="Email"
                        HeaderText="Email" />

                    <asp:BoundField
                        DataField="OrderDate"
                        HeaderText="Order Date"
                        DataFormatString="{0:MMM dd, yyyy}" />

                    <asp:BoundField
                        DataField="TotalAmount"
                        HeaderText="Total"
                        DataFormatString="{0:C2}" />

                    <asp:BoundField
                        DataField="PaymentStatus"
                        HeaderText="Payment" />

                    <asp:TemplateField HeaderText="Delivery Status">

                        <ItemTemplate>

                            <asp:DropDownList
                                ID="ddlStatus"
                                runat="server"
                                CssClass="form-select form-select-sm">

                                <asp:ListItem
                                    Value="Pending"
                                    Text="Pending" />

                                <asp:ListItem
                                    Value="Out for Delivery"
                                    Text="Out for Delivery" />

                                <asp:ListItem
                                    Value="Delivered"
                                    Text="Delivered" />

                                <asp:ListItem
                                    Value="Cancelled"
                                    Text="Cancelled" />

                            </asp:DropDownList>

                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">

                        <ItemTemplate>

                            <asp:Button
                                ID="btnUpdate"
                                runat="server"
                                Text="Update Status"
                                CssClass="btn btn-sm btn-primary"
                                CommandName="SaveStatus"
                                CommandArgument='<%# Container.DataItemIndex %>'
                                CausesValidation="false" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

            <p class="form-text">
                Cancelled orders cannot be reopened.
                Delivered orders cannot be cancelled here.
            </p>

        </asp:Panel>

    </div>

</asp:Content>
