
<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="BookNest.Admin.Users" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4 bn-admin-management">

        <h2>Admin - User Management</h2>
        <p>View, edit and manage registered customers.</p>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <asp:GridView ID="gvUsers"
            runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="UserID"
            CssClass="table table-bordered"
            EmptyDataText="No customers found."
            OnRowEditing="gvUsers_RowEditing"
            OnRowCancelingEdit="gvUsers_RowCancelingEdit"
            OnRowUpdating="gvUsers_RowUpdating"
            OnRowDeleting="gvUsers_RowDeleting">

            <Columns>

                <asp:BoundField
                    DataField="UserID"
                    HeaderText="ID"
                    ReadOnly="true" />

                <asp:TemplateField HeaderText="Full Name">
                    <ItemTemplate>
                        <%#: Eval("FullName") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditName"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            Text='<%# Bind("FullName") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Username">
                    <ItemTemplate>
                        <%#: Eval("Username") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditUsername"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="50"
                            Text='<%# Bind("Username") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email"
                    ReadOnly="true" />

                <asp:TemplateField HeaderText="Phone">
                    <ItemTemplate>
                        <%#: Eval("Phone") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditPhone"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="20"
                            Text='<%# Bind("Phone") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Address">
                    <ItemTemplate>
                        <%#: Eval("Address") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditAddress"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="255"
                            Text='<%# Bind("Address") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:BoundField
                    DataField="CreatedAt"
                    HeaderText="Registered"
                    DataFormatString="{0:MMM dd, yyyy}"
                    ReadOnly="true" />

                <asp:CommandField
                    ShowEditButton="true"
                    ButtonType="Button"
                    ControlStyle-CssClass="btn btn-sm btn-primary" />

                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:Button ID="btnDeleteUser"
                            runat="server"
                            Text="Delete"
                            CommandName="Delete"
                            CausesValidation="false"
                            CssClass="btn btn-sm btn-outline-danger"
                            OnClientClick="return confirm('Delete this customer account? This cannot be undone.');" />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>
