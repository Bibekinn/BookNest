
<%@ Page Title="Create Account" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BookNest.Register" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="bn-register-page" aria-labelledby="title">

        <div class="bn-register-shell">

            <!-- INTRO -->
            <div class="bn-register-intro">

                <span class="bn-register-eyebrow">
                    YOUR NEXT CHAPTER STARTS HERE
                </span>

                <h1 id="title">Join BookNest.</h1>

                <p>
                    Create your account and discover your next
                    favorite read.
                </p>

            </div>

            <!-- REGISTRATION CARD -->
            <div class="bn-register-card">

                <div class="bn-register-card-header">
                    <h2>Create an account</h2>
                    <p>Fill in your details to get started.</p>
                </div>

                <!-- SERVER ERRORS -->
                <asp:Panel ID="MessagePanel"
                    runat="server"
                    Visible="false"
                    CssClass="alert alert-danger"
                    role="alert">

                    <asp:Label ID="MessageLabel"
                        runat="server" />

                </asp:Panel>

                <!-- VALIDATION SUMMARY -->
                <asp:ValidationSummary
                    ID="RegisterValidationSummary"
                    runat="server"
                    CssClass="alert alert-danger"
                    HeaderText="Please correct the following:"
                    DisplayMode="BulletList" />

                <!-- FULL NAME -->
                <div class="bn-register-field">

                    <asp:Label ID="FullNameLabel"
                        runat="server"
                        AssociatedControlID="FullNameBox"
                        CssClass="form-label">
                        Full name
                    </asp:Label>

                    <asp:TextBox ID="FullNameBox"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="100"
                        autocomplete="name"
                        placeholder="Your full name" />

                    <asp:RequiredFieldValidator
                        ID="FullNameRequiredValidator"
                        runat="server"
                        ControlToValidate="FullNameBox"
                        CssClass="text-danger small"
                        ErrorMessage="Please enter your full name."
                        Display="Dynamic"
                        SetFocusOnError="true" />

                </div>

                <!-- EMAIL -->
                <div class="bn-register-field">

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

                <!-- PASSWORD ROW -->
                <div class="row">

                    <div class="col-12 col-md-6">

                        <div class="bn-register-field">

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
                                autocomplete="new-password"
                                placeholder="Create password" />

                            <asp:RequiredFieldValidator
                                ID="PasswordRequiredValidator"
                                runat="server"
                                ControlToValidate="PasswordBox"
                                CssClass="text-danger small"
                                ErrorMessage="Please enter a password."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                            <asp:RegularExpressionValidator
                                ID="PasswordFormatValidator"
                                runat="server"
                                ControlToValidate="PasswordBox"
                                CssClass="text-danger small"
                                ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,}$"
                                ErrorMessage="Use at least 8 characters, including a letter and a number."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                        </div>

                    </div>

                    <div class="col-12 col-md-6">

                        <div class="bn-register-field">

                            <asp:Label ID="ConfirmPasswordLabel"
                                runat="server"
                                AssociatedControlID="ConfirmPasswordBox"
                                CssClass="form-label">
                                Confirm password
                            </asp:Label>

                            <asp:TextBox ID="ConfirmPasswordBox"
                                runat="server"
                                TextMode="Password"
                                CssClass="form-control"
                                MaxLength="128"
                                autocomplete="new-password"
                                placeholder="Confirm password" />

                            <asp:RequiredFieldValidator
                                ID="ConfirmPasswordRequiredValidator"
                                runat="server"
                                ControlToValidate="ConfirmPasswordBox"
                                CssClass="text-danger small"
                                ErrorMessage="Please confirm your password."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                            <asp:CompareValidator
                                ID="PasswordCompareValidator"
                                runat="server"
                                ControlToValidate="ConfirmPasswordBox"
                                ControlToCompare="PasswordBox"
                                CssClass="text-danger small"
                                ErrorMessage="The passwords do not match."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                        </div>

                    </div>

                </div>

                <!-- OPTIONAL DETAILS -->
                <div class="row">

                    <div class="col-12 col-md-6">

                        <div class="bn-register-field">

                            <asp:Label ID="PhoneLabel"
                                runat="server"
                                AssociatedControlID="PhoneBox"
                                CssClass="form-label">
                                Phone <span class="bn-optional">(optional)</span>
                            </asp:Label>

                            <asp:TextBox ID="PhoneBox"
                                runat="server"
                                TextMode="Phone"
                                CssClass="form-control"
                                MaxLength="20"
                                autocomplete="tel"
                                placeholder="Your phone number" />

                            <asp:RegularExpressionValidator
                                ID="PhoneFormatValidator"
                                runat="server"
                                ControlToValidate="PhoneBox"
                                CssClass="text-danger small"
                                ValidationExpression="^[0-9+\-\s()]{7,20}$"
                                ErrorMessage="Please enter a valid phone number."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                        </div>

                    </div>

                    <div class="col-12 col-md-6">

                        <div class="bn-register-field">

                            <asp:Label ID="AddressLabel"
                                runat="server"
                                AssociatedControlID="AddressBox"
                                CssClass="form-label">
                                Address <span class="bn-optional">(optional)</span>
                            </asp:Label>

                            <asp:TextBox ID="AddressBox"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="2"
                                CssClass="form-control"
                                MaxLength="255"
                                autocomplete="street-address"
                                placeholder="Your address" />

                        </div>

                    </div>

                </div>

                <div class="bn-register-hint">
                    Password must contain at least 8 characters,
                    including a letter and a number.
                </div>

                <!-- SUBMIT -->
                <asp:Button ID="RegisterButton"
                    runat="server"
                    Text="Create Account"
                    CssClass="btn bn-register-submit"
                    OnClick="RegisterButton_Click" />

                <!-- LOGIN LINK -->
                <div class="bn-register-divider">
                    <span>Already a member?</span>
                </div>

                <a runat="server"
                   href="~/Login"
                   class="bn-register-login">
                    Sign in to your account
                </a>

            </div>

            <p class="bn-register-footer-note">
                A better reading journey starts here.
            </p>

        </div>

    </main>

</asp:Content>
