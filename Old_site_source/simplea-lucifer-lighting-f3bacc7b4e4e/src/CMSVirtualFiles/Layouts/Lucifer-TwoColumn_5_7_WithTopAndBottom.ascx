<%@ Control Language="C#" Inherits="CMS.PortalControls.CMSAbstractLayout" %> 
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.PortalControls" Assembly="CMS.PortalControls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.DocumentEngine" Assembly="CMS.DocumentEngine" %>
<div class="row">
  <div class="col-xs-12">
    <cms:CMSWebPartZone ZoneID="zoneTop" runat="server" />      
  </div>
</div>
<div class="row">
  <div class="col-xs-5">
    <cms:CMSWebPartZone ZoneID="zoneLeftColumn" runat="server" />      
  </div>
  <div class="col-xs-7">
    <cms:CMSWebPartZone ZoneID="zoneRightColumn" runat="server" />      
  </div>
</div>
<div class="row">
  <div class="col-xs-12">
    <cms:CMSWebPartZone ZoneID="zoneBottom" runat="server" />      
  </div>
</div>