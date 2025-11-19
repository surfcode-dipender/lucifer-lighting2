<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-list-item">
  <a class="thumb" href="<%# LuciferCultureAgnostic(SearchResultUrl(false)) %>">
    <img src="<%# LuciferImageResizer(GetSearchValue("FullSize").ToString(), "150", "150") %>">
  </a>
  <h4>
    <a href="<%# LuciferCultureAgnostic(SearchResultUrl(false)) %>">
      <%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? GetSearchValue("ModelNumberInt") : GetSearchValue("ModelNumberDom") %>
    </a>
  </h4>
  <h5><%# GetSearchValue("Description") %></h5>
  <small>
    <a class="link--grey" target="_blank" href="<%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? GetSearchValue("SpecSheetInt") : GetSearchValue("SpecSheetDom") %>">Download Spec Sheet</a>
  </small>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />