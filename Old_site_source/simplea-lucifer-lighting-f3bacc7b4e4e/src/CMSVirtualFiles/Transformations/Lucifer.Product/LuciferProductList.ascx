<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-list-item<%# ((DataItemIndex + 1) % 3 == 0) ? " no-margin" : "" %>">
  <a class="thumb" href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
    <img src="<%# LuciferImageResizer(Eval<string>("FullSize"), "147", "147", "crop") %>" />
  </a>
  <h4>
    <a href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
      <%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("ModelNumberInt") : Eval("ModelNumberDom") %>
    </a>
  </h4>
  <h5><%# Eval("Description") %></h5>
  <small>
    <a class="link--grey" target="_blank" href="<%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("SpecSheetInt") : Eval("SpecSheetDom") %>">Download Spec Sheet</a>
  </small>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />