<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="ProductPreview">
<div class="ProductBox">
<div class="ProductTitle">
  <a href="<%# GetDocumentUrl() %>"><%# EvalText("SKUName", true) %></a>
</div>
<div class="ProductImage">
  <img src="<%# GetSKUImageUrl(100) %>" alt="<%# EvalText("SKUName", true) %>" />
</div>
<div class="ProductFooter">
  our price: <span class="ProductPrice"><%# GetSKUFormattedPrice() %></span><br />
  <a href="<%# GetDocumentUrl() %>" class="LinkMore">more</a>
</div>
</div>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />