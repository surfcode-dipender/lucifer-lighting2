<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="slide">
  <img src="<%# LuciferImageResizerPadPortrait(Eval<string>("FullSize"), "575", "369", "ffffff") %>" />
  <p class="in-img-details"><a href="<%# CMS.CMSHelper.TreeHelper.SelectSingleNode(Eval<int>("NodeID")).Parent.NodeAliasPath %>"><%# CMS.CMSHelper.TreeHelper.SelectSingleNode(Eval<int>("NodeID")).Parent.DocumentName %>
    <%# CMS.CMSHelper.TreeHelper.SelectSingleNode(Eval<int>("NodeID")).Parent["Location"] != "" ? "<br />" + CMS.CMSHelper.TreeHelper.SelectSingleNode(Eval<int>("NodeID")).Parent["Location"] : "" %>
    <%# Eval<string>("PhotoCredit") != "" ? "<br />Credit: " + Eval<string>("PhotoCredit") : "" %></a>
  </p>
</div>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />