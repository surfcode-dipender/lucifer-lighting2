<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-list-item<%# ((DataItemIndex + 1) % 3 == 0) ? " no-margin" : "" %>">
  <a class="thumb" href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
    <img src="<%# LuciferGalleryFirstImage(Eval<int>("DocumentNodeID")) %>" />
  </a>
  <h4>
    <a href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
      <%# Eval("Name") %>
    </a>
  </h4>
  <h5><%# Eval("Location") %></h5>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />