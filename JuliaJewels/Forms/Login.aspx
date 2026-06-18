<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="JuliaJewels.Forms.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <%--   <link rel="stylesheet" href="../Other.css">--%>
    <title></title>

</head>
<body>
    <form id="form1" runat="server" class="form">
        
        <asp:Panel runat="server" ID="pnlLogin"  Height="78%" Width="100%">
            <asp:Login ID="Login1" runat="server" OnAuthenticate="Login1_Authenticate" style="position:absolute; top: 229px; left: 543px; width: 66px"></asp:Login>
            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Forms/ForgotPassword.aspx" Style="z-index: 1; left: 540px; top: 401px; position: absolute">Forgot Password</asp:HyperLink>
            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Forms/NewUser.aspx" Style="z-index: 1; left: 712px; top: 397px; position: absolute">Create New User</asp:HyperLink>
            <asp:Image ID="Image1" runat="server" ImageUrl="~/Icons/LOGO.png" style="z-index: 1; left: 496px; top: 4px; position: absolute; height: 230px; width: 398px" />
        </asp:Panel>
    </form>
</body>
</html>
