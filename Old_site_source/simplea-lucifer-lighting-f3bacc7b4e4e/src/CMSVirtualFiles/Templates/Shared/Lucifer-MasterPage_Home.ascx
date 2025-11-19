<%@ Control Language="C#" Inherits="CMS.PortalControls.CMSAbstractLayout" %> 
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.PortalControls" Assembly="CMS.PortalControls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.DocumentEngine" Assembly="CMS.DocumentEngine" %>
<div class="homepage-layout" style="padding-top:52px;">
<header class="navbar navbar-fixed-top">
    <cms:CMSWebPartZone ZoneID="zoneHeader" runat="server" />
</header>
    <cms:CMSWebPartZone ZoneID="zoneContent" runat="server" />
<footer>
    <cms:CMSWebPartZone ZoneID="zoneFooter" runat="server" />
</footer>
</div>

<!-- Google Analytics --> 
<script type="text/javascript">

  var _gaq= _gaq || [];
  _gaq.push(['_setAccount', 'UA-20349134-1']);
  _gaq.push(['_trackPageview']);

  (function() {
    var ga= document.createElement('script'); ga.type= 'text/javascript'; ga.async= true;
    ga.src= ('https:'== document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
    var s= document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(ga, s);
  })();

</script>