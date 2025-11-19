<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><img src="<%# LuciferImageResizer(Eval<string>("FullSize"), "54", "54") %>" />
<img src="<%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? LuciferImageResizer(Eval<string>("SchematicInt"), "54", "54") : LuciferImageResizer(Eval<string>("SchematicDom"), "54", "54") %>" />
<%# Eval<string>("AdditionalPhoto1") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto1"), "54", "54") + "' />" : "" %>
<%# Eval<string>("AdditionalPhoto2") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto2"), "54", "54") + "' />" : "" %>
<%# Eval<string>("AdditionalPhoto3") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto3"), "54", "54") + "' />" : "" %>
<%# Eval<string>("AdditionalPhoto4") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto4"), "54", "54") + "' />" : "" %>
<%# Eval<string>("AdditionalPhoto5") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto5"), "54", "54") + "' />" : "" %>
<%# Eval<string>("AdditionalPhoto6") != "" ? "<img src='" + LuciferImageResizer(Eval<string>("AdditionalPhoto6"), "54", "54") + "' />" : "" %><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />