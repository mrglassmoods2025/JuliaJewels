<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NewUser.aspx.cs" Inherits="JuliaJewels.Forms.NewUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Other.css">
    <style type="text/css">
        .NewUserTable {
            z-index: 1;
            left: 393px;
            top: 8px;
            position: absolute;
            height: 587px;
            width: 429px;
        }
        .auto-style2 {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p class="auto-style2">Please add new user information so they can have access to the application</p>
            <asp:Panel ID="Panel1" runat="server" Height="670px" Style="position: relative">
                <asp:Table ID="Table1" runat="server" CssClass="NewUserTable">
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server" ColumnSpan="1" Font-Bold="True" HorizontalAlign="Center">User Information</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">First Name</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserFName" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Middle Init</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="tztUserMI" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Last Name</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserLName" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Address</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserAddress" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Address 2</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserAddress2" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">City</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserCity" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">State</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:DropDownList ID="ddlUserState" OnLoad="ddlUserState_Load" runat="server"></asp:DropDownList>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Zip Code</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserZipCode" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Phone Number</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserPhone" TextMode="Phone" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">DOB</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtDOB" runat="server" TextMode="Date"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Email Address</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserEmailAddress" TextMode="Email" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>                   
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">User Name</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtUserName" runat="server" OnUnload="txtUserName_Unload"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Password</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="txtPassword" TextMode="Password" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">Role</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:DropDownList ID="ddlRole" runat="server" OnLoad="ddlRole_Load"></asp:DropDownList>
                        </asp:TableCell>
                    </asp:TableRow>                  
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">
                            <asp:Button ID="btnAddUser" runat="server" CssClass="button" Text="Add New User" OnClick="btnAddUser_Click" />
                        </asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:Button ID="btnUpdateUser" runat="server" CssClass="button" Text="Update User" />
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
