<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ResultsCount.ascx.cs" Inherits="CMSWebParts_Lucifer_ResultsCount" %>

<asp:Panel ID="ResultsCountWrapper" runat="server">
    <span class="numeral"><asp:Literal ID="ResultsCount" runat="server" /></span><span> <asp:Literal runat="server" ID="ResultLabel" /></span>
</asp:Panel>