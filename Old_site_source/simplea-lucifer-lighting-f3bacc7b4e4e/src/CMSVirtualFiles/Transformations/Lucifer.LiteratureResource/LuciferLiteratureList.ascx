<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="literature-list-item<%# DataItemIndex % 5 == 0 ? " first-of-row" : "" %>">
  <a target="_blank" href="<%# LuciferCultureAgnostic(Eval<string>("ResourceAsset")) %>">
    <img src="<%# LuciferImageResizer(Eval<string>("Thumbnail"), "165", "224") %>" />
  </a>
  <a class="link--download--blue" download href="<%# LuciferCultureAgnostic(Eval<string>("ResourceAsset")) %>">Download</a>
  <a target="_blank" href="<%# LuciferCultureAgnostic(Eval<string>("ResourceAsset")) %>">
    <h4><%# Eval<string>("ResourceName") %></h4>
  </a>
  <p><%# Eval<string>("Description") %></p>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />