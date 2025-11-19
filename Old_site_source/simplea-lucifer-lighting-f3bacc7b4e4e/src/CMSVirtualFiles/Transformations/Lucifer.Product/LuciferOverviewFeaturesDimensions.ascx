<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><div class="tabbed-content-tabs">
  <div class="tab"><h5 class="link--grey current">OVERVIEW</h5></div><div class="tab"><h5 class="link--grey">FEATURES</h5></div><div class="tab"><h5 class="link--grey">DIMENSIONS</h5></div>
</div>
<div class="tabbed-content-wrapper column-section">
  <p class="tabbed-content current">
  <%# Eval<string>("Overview") %>
  </p>
  <p class="tabbed-content">
  <%# Eval<string>("Features") %>
  </p>
  <p class="tabbed-content">
  <%# Eval<string>("Dimensions") %>
  </p>
</div><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />