<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Main.aspx.cs" Inherits="JuliaJewels.Forms.Main" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Julia Jewelry — Crafted Elegance, Timeless Beauty</title>
</head>
<body style="height: 893px">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div style="height: 878px">
            <asp:Panel ID="Panel1" runat="server" Style="z-index: 1; left: 10px; top: 15px; position: absolute; height: 48px; width: 1143px">
                <asp:Button ID="btnLogin" runat="server" Style="z-index: 1; left: 951px; top: -9px; position: absolute; width: 197px;" Text="Employee Login" />
                <asp:Label ID="Label1" runat="server" Style="z-index: 1; left: 0px; top: -1px; position: absolute; width: 1039px; text-align: center; font-size: xx-large; height: 48px; font-weight: 700;" Text="Julia Jewelry - Crafted Elegance, Timeless Beauty"></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlBracelets" runat="server" Style="z-index: 1; left: 12px; top: 77px; position: absolute; height: 664px; width: 1503px" Height="100%">
                <ajaxToolkit:TabContainer ID="TabContainer1" runat="server" Style="z-index: 1; left: 0px; top: 0px; position: absolute" ActiveTabIndex="8" Height="100%" Width="121%">
                    <ajaxToolkit:TabPanel ID="TabPanel11" runat="server" HeaderText="TabPanel11">
                        <HeaderTemplate>
                            Customer Information
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel15" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Bracelets
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel16" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                        <HeaderTemplate>
                            Necklaces
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlNecklaces" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                        <HeaderTemplate>
                            Pendants
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlPendants" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel4">
                        <HeaderTemplate>
                            Bible Covers
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel4" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel5">
                        <HeaderTemplate>
                            Pocket Sets
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel5" runat="server" Style="z-index: 1; left: 12px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel6">
                        <HeaderTemplate>
                            Belt Buckles
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel6" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel7">
                        <HeaderTemplate>
                            Solitare Rings
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="Panel7" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel8" runat="server" HeaderText="TabPanel8">
                        <HeaderTemplate>
                            Crystal Hoops
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlCrystalHoops" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel9" runat="server" HeaderText="TabPanel9">
                        <HeaderTemplate>
                            Layered Chains
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlLayerChains" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel ID="TabPanel10" runat="server" HeaderText="TabPanel10">
                        <HeaderTemplate>
                            Woven Cuffs
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Panel ID="pnlWovenCuffs" runat="server" Style="z-index: 1; left: 12px; top: 54px; position: absolute; height: 100%; width: 100%">
                            </asp:Panel>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                </ajaxToolkit:TabContainer>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
