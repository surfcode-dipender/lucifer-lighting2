<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><address>
<strong><%# Eval<string>("RepName") %></strong><br />
<%# Eval<string>("Address") != "" ? Eval<string>("Address").Replace("\n","<br />") + "<br />" : "" %>
<%# Eval<string>("Phone") != "" ? "Phone: " + Eval<string>("Phone") + "<br />" : "" %>
<%# Eval<string>("Fax") != "" ? "Fax: " + Eval<string>("Fax") + "<br />" : "" %>
<%# Eval<string>("Email") != "" ? "<a href='mailto:" + Eval<string>("Email") + "'>" + Eval<string>("Email") + "</a><br />" : "" %>
<%# Eval<string>("Website") != "" ? "<a target='_blank' href='" + Eval<string>("Website") + "'>" + Eval<string>("Website") + "</a><br />" : "" %>
</address>
<br /><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />