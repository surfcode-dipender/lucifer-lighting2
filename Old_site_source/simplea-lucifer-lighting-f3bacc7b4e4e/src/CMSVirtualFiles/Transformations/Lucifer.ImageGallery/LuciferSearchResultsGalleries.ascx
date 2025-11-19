<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-list-item">
  <a class="thumb" href="<%# LuciferCultureAgnostic(SearchResultUrl(false)) %>">
    <%# GetSearchValue("DocumentNodeID") is Int32 ? "<img src='" + LuciferGalleryFirstImage(Convert.ToInt32(GetSearchValue("DocumentNodeID"))) + "' />" : "" %>
  </a>
  <h4>
    <a href="<%# LuciferCultureAgnostic(SearchResultUrl(false)) %>">
      <%# GetSearchValue("Name") %>
    </a>
  </h4>
  <h5><%# GetSearchValue("Location") %></h5>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />