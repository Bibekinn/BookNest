
<%@ Page Title="Manage Feedback" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="BookNest.Admin.Feedback" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4 bn-admin-management">

        <h2>Admin - Feedback Management</h2>

        <p>
            View and manage feedback submitted
            by customers and website visitors.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <div class="mb-3">

            <strong>Total Feedback:</strong>
            <asp:Label ID="lblTotalFeedback"
                runat="server" />

            <span class="ms-3">
                <strong>Unread:</strong>
                <asp:Label ID="lblUnreadFeedback"
                    runat="server" />
            </span>

        </div>

        <asp:Panel ID="pnlFeedback"
            runat="server">

            <asp:GridView ID="gvFeedback"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="FeedbackID"
                CssClass="table table-bordered"
                EmptyDataText="No feedback has been submitted yet."
                OnRowCommand="gvFeedback_RowCommand"
                OnRowDataBound="gvFeedback_RowDataBound">

                <Columns>

                    <asp:BoundField
                        DataField="FeedbackID"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="FullName"
                        HeaderText="Name"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="Email"
                        HeaderText="Email"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="FeedbackType"
                        HeaderText="Category"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="Message"
                        HeaderText="Feedback"
                        HtmlEncode="true" />

                    <asp:BoundField
                        DataField="SubmittedAt"
                        HeaderText="Submitted"
                        DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />

                    <asp:TemplateField HeaderText="Status">

                        <ItemTemplate>

                            <asp:Label ID="lblStatus"
                                runat="server" />

                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">

                        <ItemTemplate>

                            <asp:Button ID="btnMarkRead"
                                runat="server"
                                Text="Mark as Read"
                                CssClass="btn btn-sm btn-primary"
                                CommandName="MarkRead"
                                CommandArgument='<%# Container.DataItemIndex %>'
                                CausesValidation="false" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </asp:Panel>

    </div>

</asp:Content>
