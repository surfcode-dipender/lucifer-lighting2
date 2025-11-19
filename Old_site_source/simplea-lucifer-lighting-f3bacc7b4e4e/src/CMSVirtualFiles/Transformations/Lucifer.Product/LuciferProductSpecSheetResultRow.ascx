<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="result-row">
  <a target="_blank" href="<%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("SpecSheetInt") : Eval("SpecSheetDom") %>"><%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("ModelNumberInt") : Eval("ModelNumberDom") %> SPECIFICATION SHEET</a>
  <a target="_blank" class="download-arrow-btn" href="<%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("SpecSheetInt") : Eval("SpecSheetDom") %>"></a>
</div>

<%# (CMSContext.CurrentUser.PreferredCultureCode == "en-US" && !String.IsNullOrEmpty(Eval<string>("SpecSheetDom2"))) ?
"<div class='result-row'><a target='_blank' href='" + Eval("SpecSheetDom2") + "'>" + Eval("ModelNumberDom") + " ALT. SPECIFICATION SHEET</a><a target='_blank' class='download-arrow-btn' href='" + Eval("SpecSheetDom2") + "'></a></div>" : "" %>

<%# (CMSContext.CurrentUser.PreferredCultureCode == "en-GB" && !String.IsNullOrEmpty(Eval<string>("SpecSheetInt2"))) ?
"<div class='result-row'><a target='_blank' href='" + Eval("SpecSheetInt2") + "'>" + Eval("ModelNumberInt") + " ALT. SPECIFICATION SHEET</a><a target='_blank' class='download-arrow-btn' href='" + Eval("SpecSheetInt2") + "'></a></div>" : "" %><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />