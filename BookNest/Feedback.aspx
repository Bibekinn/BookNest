
<%@ Page Title="Send Feedback" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="BookNest.Feedback" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-4">

        <h2>Send Us Your Feedback</h2>

        <p>
            We value your feedback. Share your experience
            and help us improve BookNest.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <asp:Panel ID="pnlFeedback"
            runat="server">

            <div class="card">
                <div class="card-body p-4">

                    <asp:ValidationSummary
                        ID="FeedbackValidationSummary"
                        runat="server"
                        ValidationGroup="Feedback"
                        DisplayMode="BulletList"
                        CssClass="text-danger mb-3" />

                    <div class="mb-3">

                        <asp:Label ID="lblFullName"
                            runat="server"
                            AssociatedControlID="txtFullName"
                            CssClass="form-label">
                            Full Name
                        </asp:Label>

                        <asp:TextBox ID="txtFullName"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            autocomplete="name" />

                        <asp:RequiredFieldValidator
                            ID="rfvFullName"
                            runat="server"
                            ControlToValidate="txtFullName"
                            ValidationGroup="Feedback"
                            ErrorMessage="Full name is required."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                    </div>

                    <div class="mb-3">

                        <asp:Label ID="lblEmail"
                            runat="server"
                            AssociatedControlID="txtEmail"
                            CssClass="form-label">
                            Email Address
                        </asp:Label>

                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            TextMode="Email"
                            CssClass="form-control"
                            MaxLength="150"
                            autocomplete="email" />

                        <asp:RequiredFieldValidator
                            ID="rfvEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationGroup="Feedback"
                            ErrorMessage="Email is required."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="revEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationGroup="Feedback"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Please enter a valid email address."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                    </div>

                    <div class="mb-3">

                        <asp:Label ID="lblType"
                            runat="server"
                            AssociatedControlID="ddlFeedbackType"
                            CssClass="form-label">
                            Feedback Category
                        </asp:Label>

                        <asp:DropDownList
                            ID="ddlFeedbackType"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem
                                Value=""
                                Text="Select a category" />

                            <asp:ListItem
                                Value="General"
                                Text="General Feedback" />

                            <asp:ListItem
                                Value="Website"
                                Text="Website Experience" />

                            <asp:ListItem
                                Value="Service"
                                Text="Customer Service" />

                            <asp:ListItem
                                Value="Delivery"
                                Text="Delivery Experience" />

                            <asp:ListItem
                                Value="Suggestion"
                                Text="Suggestion" />

                            <asp:ListItem
                                Value="Complaint"
                                Text="Complaint" />

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="rfvType"
                            runat="server"
                            ControlToValidate="ddlFeedbackType"
                            InitialValue=""
                            ValidationGroup="Feedback"
                            ErrorMessage="Please select a feedback category."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                    </div>

                    <div class="mb-3">

                        <asp:Label ID="lblFeedbackText"
                            runat="server"
                            AssociatedControlID="txtFeedback"
                            CssClass="form-label">
                            Your Feedback
                        </asp:Label>

                        <asp:TextBox ID="txtFeedback"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="5"
                            CssClass="form-control"
                            MaxLength="1000"
                            placeholder="Tell us about your experience..." />

                        <asp:RequiredFieldValidator
                            ID="rfvFeedback"
                            runat="server"
                            ControlToValidate="txtFeedback"
                            ValidationGroup="Feedback"
                            ErrorMessage="Please enter your feedback."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                        <asp:CustomValidator
                            ID="cvFeedbackLength"
                            runat="server"
                            ControlToValidate="txtFeedback"
                            ValidationGroup="Feedback"
                            OnServerValidate="cvFeedbackLength_ServerValidate"
                            ErrorMessage="Feedback must be between 10 and 1000 characters."
                            CssClass="text-danger small"
                            Display="Dynamic" />

                        <div class="form-text">
                            Minimum 10 characters, maximum 1000.
                        </div>

                    </div>

                    <!-- Spam protection field, hidden from visitors -->
                    <div style="display:none"
                        aria-hidden="true">

                        <asp:TextBox ID="txtWebsite"
                            runat="server"
                            autocomplete="off"
                            TabIndex="-1" />

                    </div>

                    <asp:Button
                        ID="btnSubmitFeedback"
                        runat="server"
                        Text="Submit Feedback"
                        ValidationGroup="Feedback"
                        CssClass="btn btn-primary"
                        OnClick="btnSubmitFeedback_Click" />

                </div>
            </div>

        </asp:Panel>

        <div class="mt-3">

            <a runat="server"
                href="~/Default.aspx"
                class="btn btn-outline-secondary">
                Back to Home
            </a>

        </div>

    </div>

</asp:Content>
