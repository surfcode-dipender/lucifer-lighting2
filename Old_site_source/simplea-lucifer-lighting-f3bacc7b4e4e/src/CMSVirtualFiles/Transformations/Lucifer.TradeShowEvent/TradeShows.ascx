<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="col-xs-4">
	<h3 class="underline--dotted-blue" style="color: rgb(35, 31, 32); -webkit-text-stroke-width: 0.300000011920929px;">
			<%# Eval("Name") %>
    </h3>
	
    <span style="font-size:12px;"><%# Eval("Place") %></span>
    <br style="line-height: 15.5844163894653px; -webkit-text-stroke-width: 0.300000011920929px; font-size: 11.8181819915771px;">
	<span style="line-height: 1.42857;"><%# Eval("Date") %></span>
    <br style="line-height: 15.5844163894653px; -webkit-text-stroke-width: 0.300000011920929px; font-size: 11.8181819915771px;">
    <span style="line-height: 15.5844px;"><%# Eval("City") %></span>
    <br style="line-height: 15.5844163894653px; -webkit-text-stroke-width: 0.300000011920929px; font-size: 11.8181819915771px;">
	<p style="-webkit-text-stroke-width: 0.300000011920929px; line-height: 15.5844163894653px;">      
      <a href="<%# Eval("Page") %>" target="_blank"><span style="line-height: 1.42857; background-color: rgb(247, 248, 248);">View event page</span></a>
    </p>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />