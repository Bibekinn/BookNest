<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="BookNest.Profile" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="bn-profile-page" aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">My Profile</h1>
            <p class="page-banner-sub">Manage your BookNest account details, photo, and password.</p>
        </section>

        <div class="row justify-content-center section-space">
            <div class="col-12 col-lg-10">
                <asp:Panel ID="ErrorPanel" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
                    <asp:Label ID="ErrorLabel" runat="server"></asp:Label>
                </asp:Panel>

                <asp:Panel ID="SuccessPanel" runat="server" Visible="false" CssClass="alert alert-success" role="status">
                    <asp:Label ID="SuccessLabel" runat="server"></asp:Label>
                </asp:Panel>

                <div class="row g-4">
                    <div class="col-12 col-lg-7">
                        <div class="card contact-card h-100">
                            <div class="card-body p-4">
                                <h2 class="contact-card-title">Profile Details</h2>

                                <div class="d-flex flex-column flex-sm-row align-items-sm-center gap-3 mb-4">
                                    <asp:Image ID="ProfilePhotoImage" runat="server" CssClass="profile-photo-preview"
                                        AlternateText="Profile photo" />
                                    <div class="flex-grow-1">
                                        <div class="form-label">Profile photo</div>
                                        <asp:FileUpload ID="PhotoUpload" runat="server" CssClass="form-control"
                                            accept=".jpg,.jpeg,.png,.webp" />
                                        <div class="form-text">JPG, PNG, or WebP. Maximum 2 MB.</div>
                                        <div class="form-check mt-2">
                                            <asp:CheckBox ID="RemovePhotoCheckBox" runat="server" CssClass="form-check-input" />
                                            <asp:Label ID="RemovePhotoLabel" runat="server" AssociatedControlID="RemovePhotoCheckBox"
                                                CssClass="form-check-label">Remove current photo</asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <asp:ValidationSummary ID="ProfileValidationSummary" runat="server"
                                    ValidationGroup="Profile" CssClass="alert alert-danger"
                                    HeaderText="Please correct the following:" DisplayMode="BulletList" />

                                <div class="mb-3">
                                    <asp:Label ID="UsernameLabel" runat="server" AssociatedControlID="UsernameBox" CssClass="form-label">Username (display name)</asp:Label>
                                    <asp:TextBox ID="UsernameBox" runat="server" CssClass="form-control" MaxLength="50" autocomplete="username"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="UsernameRequiredValidator" runat="server"
                                        ControlToValidate="UsernameBox" ValidationGroup="Profile" CssClass="text-danger small"
                                        ErrorMessage="Please enter a username." Display="Dynamic" SetFocusOnError="true">
                                    </asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="UsernameFormatValidator" runat="server"
                                        ControlToValidate="UsernameBox" ValidationGroup="Profile" CssClass="text-danger small"
                                        ValidationExpression="^[A-Za-z0-9][A-Za-z0-9._ -]{1,48}[A-Za-z0-9]$"
                                        ErrorMessage="Use 3-50 letters, numbers, spaces, dots, underscores, or hyphens. Start and end with a letter or number."
                                        Display="Dynamic" SetFocusOnError="true">
                                    </asp:RegularExpressionValidator>
                                    <div class="form-text">Shown in the navigation bar and must be unique.</div>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="FullNameLabel" runat="server" AssociatedControlID="FullNameBox" CssClass="form-label">Full name</asp:Label>
                                    <asp:TextBox ID="FullNameBox" runat="server" CssClass="form-control" MaxLength="100" autocomplete="name"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="FullNameRequiredValidator" runat="server"
                                        ControlToValidate="FullNameBox" ValidationGroup="Profile" CssClass="text-danger small"
                                        ErrorMessage="Please enter your full name." Display="Dynamic" SetFocusOnError="true">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="row">
                                    <div class="col-12 col-md-6 mb-3">
                                        <asp:Label ID="PhoneLabel" runat="server" AssociatedControlID="PhoneBox" CssClass="form-label">Phone <span class="text-muted">(optional)</span></asp:Label>
                                        <asp:TextBox ID="PhoneBox" runat="server" TextMode="Phone" CssClass="form-control" MaxLength="20" autocomplete="tel"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="PhoneFormatValidator" runat="server"
                                            ControlToValidate="PhoneBox" ValidationGroup="Profile" CssClass="text-danger small"
                                            ValidationExpression="^[0-9+\-\s()]{7,20}$"
                                            ErrorMessage="Please enter a valid phone number." Display="Dynamic" SetFocusOnError="true">
                                        </asp:RegularExpressionValidator>
                                    </div>

                                    <div class="col-12 col-md-6 mb-3">
                                        <asp:Label ID="AddressLabel" runat="server" AssociatedControlID="AddressBox" CssClass="form-label">Address <span class="text-muted">(optional)</span></asp:Label>
                                        <asp:TextBox ID="AddressBox" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" MaxLength="255" autocomplete="street-address"></asp:TextBox>
                                    </div>
                                </div>

                                <asp:Button ID="SaveProfileButton" runat="server" Text="Save Changes"
                                    ValidationGroup="Profile" CssClass="btn btn-accent"
                                    OnClick="SaveProfileButton_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-lg-5">
                        <div class="card contact-card mb-4">
                            <div class="card-body p-4">
                                <h2 class="contact-card-title">Account Information</h2>

                                <dl class="row mb-0">
                                    <dt class="col-sm-5">Email address</dt>
                                    <dd class="col-sm-7"><asp:Label ID="EmailLabel" runat="server"></asp:Label></dd>

                                    <dt class="col-sm-5">Account role</dt>
                                    <dd class="col-sm-7"><asp:Label ID="RoleLabel" runat="server"></asp:Label></dd>

                                    <dt class="col-sm-5">Member since</dt>
                                    <dd class="col-sm-7"><asp:Label ID="CreatedAtLabel" runat="server"></asp:Label></dd>
                                </dl>

                                <p class="form-text mb-0 mt-3">Email addresses and account roles can only be changed by an administrator.</p>

                                <asp:Panel ID="AdminPanel" runat="server" Visible="false" CssClass="alert alert-info mt-3 mb-0" role="status">
                                    You are signed in as an administrator.
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="card contact-card">
                            <div class="card-body p-4">
                                <h2 class="contact-card-title">Change Password</h2>

                                <asp:ValidationSummary ID="PasswordValidationSummary" runat="server"
                                    ValidationGroup="Password" CssClass="alert alert-danger"
                                    HeaderText="Please correct the following:" DisplayMode="BulletList" />

                                <div class="mb-3">
                                    <asp:Label ID="CurrentPasswordLabel" runat="server" AssociatedControlID="CurrentPasswordBox" CssClass="form-label">Current password</asp:Label>
                                    <asp:TextBox ID="CurrentPasswordBox" runat="server" TextMode="Password" CssClass="form-control"
                                        MaxLength="128" autocomplete="current-password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="CurrentPasswordRequiredValidator" runat="server"
                                        ControlToValidate="CurrentPasswordBox" ValidationGroup="Password" CssClass="text-danger small"
                                        ErrorMessage="Please enter your current password." Display="Dynamic" SetFocusOnError="true">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="NewPasswordLabel" runat="server" AssociatedControlID="NewPasswordBox" CssClass="form-label">New password</asp:Label>
                                    <asp:TextBox ID="NewPasswordBox" runat="server" TextMode="Password" CssClass="form-control"
                                        MaxLength="128" autocomplete="new-password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="NewPasswordRequiredValidator" runat="server"
                                        ControlToValidate="NewPasswordBox" ValidationGroup="Password" CssClass="text-danger small"
                                        ErrorMessage="Please enter a new password." Display="Dynamic" SetFocusOnError="true">
                                    </asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="NewPasswordFormatValidator" runat="server"
                                        ControlToValidate="NewPasswordBox" ValidationGroup="Password" CssClass="text-danger small"
                                        ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,}$"
                                        ErrorMessage="Use at least 8 characters, including a letter and a number."
                                        Display="Dynamic" SetFocusOnError="true">
                                    </asp:RegularExpressionValidator>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="ConfirmPasswordLabel" runat="server" AssociatedControlID="ConfirmPasswordBox" CssClass="form-label">Confirm new password</asp:Label>
                                    <asp:TextBox ID="ConfirmPasswordBox" runat="server" TextMode="Password" CssClass="form-control"
                                        MaxLength="128" autocomplete="new-password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="ConfirmPasswordRequiredValidator" runat="server"
                                        ControlToValidate="ConfirmPasswordBox" ValidationGroup="Password" CssClass="text-danger small"
                                        ErrorMessage="Please confirm your new password." Display="Dynamic" SetFocusOnError="true">
                                    </asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="PasswordCompareValidator" runat="server"
                                        ControlToValidate="ConfirmPasswordBox" ControlToCompare="NewPasswordBox"
                                        ValidationGroup="Password" CssClass="text-danger small"
                                        ErrorMessage="The new passwords do not match."
                                        Display="Dynamic" SetFocusOnError="true">
                                    </asp:CompareValidator>
                                </div>

                                <asp:Button ID="ChangePasswordButton" runat="server" Text="Change Password"
                                    ValidationGroup="Password" CssClass="btn btn-outline-secondary"
                                    OnClick="ChangePasswordButton_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="mt-4">
                    <a class="btn btn-accent" runat="server" href="~/Logout">Log Out</a>
                </div>
            </div>
        </div>

    </main>
</asp:Content>
