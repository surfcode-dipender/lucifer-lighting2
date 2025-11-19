<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="product-model-description">
  <h2><%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("ModelNumberInt") : Eval("ModelNumberDom") %></h2>
  <h3><%# Eval<string>("Description").ToUpper() %></h3>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />