<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="press-article col-xs-4">
<p style="-webkit-text-stroke-width: 0.30000001192092896px; font-size: 12px; line-height: 17.142858505249023px;">
  <span style="color: inherit; font-size: 18px; letter-spacing: 0.5px; line-height: 1.1; -webkit-text-stroke-color: initial; -webkit-text-stroke-width: 0.3px;"><%# Eval("Title") %></span>
  <%# IfEmpty(Eval("Name"), "", "<br> "+Eval("Name")) %> 
  <br>
  <%# Eval("Date") %>
  <br>
  <a href="<%# Eval("Link") %>" target="_blank"><span style="line-height: 1.428571429; -webkit-text-stroke-width: 0.3px;"><%# Eval("LinkText") %></span></a>
  <br>
</p>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />