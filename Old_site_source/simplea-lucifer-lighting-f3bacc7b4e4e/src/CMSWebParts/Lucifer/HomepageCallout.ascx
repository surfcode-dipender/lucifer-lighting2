<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMSWebParts_Lucifer_HomepageCallout" CodeFile="~/CMSWebParts/Lucifer/HomepageCallout.ascx.cs" %>

<asp:Panel runat="server" ID="HomepageCallout">
    <asp:HyperLink ID="linkImage" runat="server" EnableViewState="True" CssClass="mainImage" />
    <div class="calloutContentWrapper">
        <div>
            <span class="header">
                <asp:HyperLink ID="litHeader"  runat="server" EnableViewState="True" />
            </span>
            <span class="subheader">
                <asp:HyperLink ID="litSubheader" runat="server" EnableViewState="True" />
            </span>
            <p><asp:Literal runat="server" ID="litDescription"></asp:Literal></p>
        </div>
        <asp:HyperLink ID="linkCta" runat="server" EnableViewState="True" CssClass="cta" />
    </div>
</asp:Panel>