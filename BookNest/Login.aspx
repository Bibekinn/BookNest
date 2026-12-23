
<%@ Page Title="Sign In" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BookNest.Login" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-auth-page">

        <div class="bn-auth-shell">

            <div class="bn-auth-heading">

                <span class="bn-eyebrow">
                    YOUR READING JOURNEY
                </span>

                <h1>Welcome back.</h1>

                <p>
                    A world of stories is waiting for you.
                    Sign in to continue your reading journey.
                </p>

            </div>

            <div class="bn-auth-card">

                <div class="bn-auth-card-heading">

                    <h2>Sign in</h2>

                    <p>
                        Enter your account details below.
                    </p>

                </div>

                <asp:Panel ID="StatusPanel"
                    runat="server"
                    Visible="false"
                    CssClass="alert alert-success"
                    role="status">

                    <asp:Label ID="StatusLabel"
                        runat="server" />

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
                    ID="LoginValidationSummary"
                    runat="server"
                    CssClass="alert alert-danger"
                    HeaderText="Please correct the following:"
                    DisplayMode="BulletList" />

                <div class="bn-auth-field">

                    <asp:Label ID="EmailLabel"
                        runat="server"
                        AssociatedControlID="EmailBox"
                        CssClass="form-label">
                        Email address
                    </asp:Label>

                    <asp:TextBox ID="EmailBox"
                        runat="server"
                        TextMode="Email"
                        CssClass="form-control"
                        MaxLength="150"
                        autocomplete="email"
                        placeholder="you@example.com" />

                    <asp:RequiredFieldValidator
                        ID="EmailRequiredValidator"
                        runat="server"
                        ControlToValidate="EmailBox"
                        CssClass="text-danger small"
                        ErrorMessage="Please enter your email address."
                        Display="Dynamic"
                        SetFocusOnError="true" />

                    <asp:RegularExpressionValidator
                        ID="EmailFormatValidator"
                        runat="server"
                        ControlToValidate="EmailBox"
                        CssClass="text-danger small"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        ErrorMessage="Please enter a valid email address."
                        Display="Dynamic"
                        SetFocusOnError="true" />

                </div>

                <div class="bn-auth-field">

                    <asp:Label ID="PasswordLabel"
                        runat="server"
                        AssociatedControlID="PasswordBox"
                        CssClass="form-label">
                        Password
                    </asp:Label>

                    <asp:TextBox ID="PasswordBox"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        MaxLength="128"
                        autocomplete="current-password"
                        placeholder="Enter your password" />

                    <asp:RequiredFieldValidator
                        ID="PasswordRequiredValidator"
                        runat="server"
                        ControlToValidate="PasswordBox"
                        CssClass="text-danger small"
                        ErrorMessage="Please enter your password."
                        Display="Dynamic"
                        SetFocusOnError="true" />

                </div>

                <div class="bn-auth-remember">

                    <asp:CheckBox ID="RememberMeBox"
                        runat="server" />

                    <asp:Label ID="RememberMeLabel"
                        runat="server"
                        AssociatedControlID="RememberMeBox">
                        Keep me signed in
                    </asp:Label>

                </div>

                <asp:Button ID="LoginButton"
                    runat="server"
                    Text="Sign In"
                    CssClass="btn bn-auth-submit"
                    OnClick="LoginButton_Click" />

                <div class="bn-auth-divider">
                    <span>New to BookNest?</span>
                </div>

                <a runat="server"
                    href="~/Register"
                    class="bn-auth-register">
                    Create an account
                </a>

            </div>

            <p class="bn-auth-footer-note">
                Good books. Great stories. Your next chapter starts here.
            </p>

        </div>

    </main>

</asp:Content>
