
<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="BookNest.Contact" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-contact-page" aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">Contact Us</h1>
            <p class="page-banner-sub">
                Have a question, suggestion or book request?
                Send us a message.
            </p>
        </section>

        <div class="row g-4">

            <div class="col-12 col-lg-5">
                <section aria-labelledby="contactIntroTitle">

                    <h2 id="contactIntroTitle">Get in Touch</h2>

                    <p>
                        Have questions about books, orders or delivery?
                        Use our contact form to send a message
                        directly to the BookNest team.
                    </p>

                    <p>
                        Looking for a specific book?
                        Include its title and author in your message.
                    </p>

                </section>
            </div>

            <div class="col-12 col-lg-7">

                <div class="card contact-card">
                    <div class="card-body p-4">

                        <h2 class="contact-card-title">
                            Send a Message
                        </h2>

                        <asp:UpdatePanel ID="ContactUpdatePanel"
                            runat="server">
                            <ContentTemplate>

                                <asp:Panel ID="SuccessPanel"
                                    runat="server"
                                    Visible="false"
                                    CssClass="alert alert-success"
                                    role="status">
                                    Thank you! Your message has been
                                    saved successfully.
                                </asp:Panel>

                                <asp:Panel ID="ErrorPanel"
                                    runat="server"
                                    Visible="false"
                                    CssClass="alert alert-danger"
                                    role="alert">

                                    <asp:Label ID="ErrorLabel"
                                        runat="server" />

                                </asp:Panel>

                                <asp:ValidationSummary
                                    ID="ContactValidationSummary"
                                    runat="server"
                                    ValidationGroup="Contact"
                                    CssClass="text-danger mb-3"
                                    DisplayMode="BulletList" />

                                <div class="mb-3">

                                    <asp:Label ID="NameLabel"
                                        runat="server"
                                        AssociatedControlID="NameBox"
                                        CssClass="form-label">
                                        Full Name
                                    </asp:Label>

                                    <asp:TextBox ID="NameBox"
                                        runat="server"
                                        CssClass="form-control"
                                        MaxLength="100" />

                                    <asp:RequiredFieldValidator
                                        ID="NameValidator"
                                        runat="server"
                                        ControlToValidate="NameBox"
                                        ValidationGroup="Contact"
                                        CssClass="text-danger small"
                                        ErrorMessage="Please enter your name."
                                        Display="Dynamic" />

                                </div>

                                <div class="mb-3">

                                    <asp:Label ID="EmailLabel"
                                        runat="server"
                                        AssociatedControlID="EmailBox"
                                        CssClass="form-label">
                                        Email Address
                                    </asp:Label>

                                    <asp:TextBox ID="EmailBox"
                                        runat="server"
                                        TextMode="Email"
                                        CssClass="form-control"
                                        MaxLength="150" />

                                    <asp:RequiredFieldValidator
                                        ID="EmailRequiredValidator"
                                        runat="server"
                                        ControlToValidate="EmailBox"
                                        ValidationGroup="Contact"
                                        CssClass="text-danger small"
                                        ErrorMessage="Please enter your email address."
                                        Display="Dynamic" />

                                    <asp:RegularExpressionValidator
                                        ID="EmailFormatValidator"
                                        runat="server"
                                        ControlToValidate="EmailBox"
                                        ValidationGroup="Contact"
                                        CssClass="text-danger small"
                                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                        ErrorMessage="Please enter a valid email address."
                                        Display="Dynamic" />

                                </div>

                                <div class="mb-3">

                                    <asp:Label ID="MessageLabel"
                                        runat="server"
                                        AssociatedControlID="MessageBox"
                                        CssClass="form-label">
                                        Your Message
                                    </asp:Label>

                                    <asp:TextBox ID="MessageBox"
                                        runat="server"
                                        TextMode="MultiLine"
                                        Rows="5"
                                        CssClass="form-control"
                                        MaxLength="1000" />

                                    <asp:RequiredFieldValidator
                                        ID="MessageValidator"
                                        runat="server"
                                        ControlToValidate="MessageBox"
                                        ValidationGroup="Contact"
                                        CssClass="text-danger small"
                                        ErrorMessage="Please enter a message."
                                        Display="Dynamic" />

                                    <asp:CustomValidator
                                        ID="MessageLengthValidator"
                                        runat="server"
                                        ControlToValidate="MessageBox"
                                        ValidationGroup="Contact"
                                        CssClass="text-danger small"
                                        ErrorMessage="Message must be between 10 and 1000 characters."
                                        OnServerValidate="MessageLengthValidator_ServerValidate"
                                        Display="Dynamic" />

                                    <div class="form-text">
                                        10–1000 characters.
                                    </div>

                                </div>

                                <asp:Button ID="SendButton"
                                    runat="server"
                                    Text="Send Message"
                                    CssClass="btn btn-accent"
                                    ValidationGroup="Contact"
                                    OnClick="SendButton_Click" />

                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </div>
                </div>

            </div>

        </div>

    </main>

</asp:Content>
