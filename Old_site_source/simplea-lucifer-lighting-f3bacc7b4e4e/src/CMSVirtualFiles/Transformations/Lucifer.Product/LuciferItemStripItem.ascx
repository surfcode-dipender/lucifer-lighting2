<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-list-item">
  <a class="thumb" href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
    <img src="<%# LuciferImageResizer(Eval<string>("FullSize"), "104", "104") %>">
  </a>
  <h4>
    <a href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
      <%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("ModelNumberInt") : Eval("ModelNumberDom") %>
    </a>
  </h4>
  <h5><%# Eval<string>("Description") %></h5>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />