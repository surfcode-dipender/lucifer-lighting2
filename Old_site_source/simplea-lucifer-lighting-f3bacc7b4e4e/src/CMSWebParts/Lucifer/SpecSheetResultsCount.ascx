<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SpecSheetResultsCount.ascx.cs" Inherits="CMSWebParts_Lucifer_SpecSheetResultsCount" %>

<asp:Panel ID="ResultsCountWrapper" runat="server">
    <span class="numeral"><asp:Literal ID="ResultsCount" runat="server" /></span><span> <asp:Literal runat="server" ID="ResultLabel" /></span>
</asp:Panel>