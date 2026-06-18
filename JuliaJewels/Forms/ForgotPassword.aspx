<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="JuliaJewels.Forms.ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="../Other.css">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <div>
            <asp:Panel ID="Panel1" runat="server" style="z-index: 1; left: 10px; top: 15px; position: absolute; height: 187px; width: 1249px">
                <asp:Table ID="Table1" runat="server" CssClass="table" style="z-index: 1; left: 311px; top: 94px; position: absolute; height: 69px; width: 355px">
                    <asp:TableRow runat="server">
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server">User Name</asp:TableCell>
                        <asp:TableCell runat="server">
                            <asp:TextBox ID="UserName" runat="server"></asp:TextBox>
</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server" ColumnSpan="2" HorizontalAlign="Right"><asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Label ID="Label1" runat="server" style="z-index: 1; left: 316px; top: 63px; position: absolute" Text="Enter your user name"></asp:Label>
                
            </asp:Panel>
        </div>
        <asp:Panel ID="Panel2" runat="server" style="z-index: 1; left: 11px; top: 214px; position: absolute; height: 189px; width: 1249px" Visible="False">
            <asp:Table ID="Table2" runat="server" CssClass="table" style="z-index: 1; left: 259px; top: 48px; position: absolute; height: 25px; width: 528px">
                <asp:TableRow runat="server">
                    <asp:TableCell runat="server">New Password</asp:TableCell>
                    <asp:TableCell runat="server"><asp:TextBox ID="pwd" runat="server"></asp:TextBox>
</asp:TableCell>
                    <asp:TableCell runat="server">Verify Password</asp:TableCell>
                    <asp:TableCell runat="server"><asp:TextBox ID="VerifyPwd" runat="server"></asp:TextBox>
</asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server">
                    <asp:TableCell runat="server" ColumnSpan="2" HorizontalAlign="Right"><asp:Button ID="btnUpdate" runat="server" CssClass="button" Text="Update" OnClick="btnUpdate_Click" /></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            
            <asp:Label ID="Label2" runat="server" CssClass="label" style="z-index: 1; left: 268px; top: 9px; position: absolute" Text="Please enter a new password"></asp:Label>
        </asp:Panel>
        </div>
    </form>
</body>
</html>
