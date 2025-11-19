<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Model Number:</td>
    <td><%# Eval("ModelNumber") %></td>
  </tr>
  <tr>
    <td>Legacy Model Number:</td>
    <td><%# Eval("LegacyModelNumber") %></td>
  </tr>
  <tr>
    <td>Description:</td>
    <td><%# Eval("Description") %></td>
  </tr>
  <tr>
    <td>Product Type:</td>
    <td><%# Eval("ProductType") %></td>
  </tr>
  <tr>
    <td>Series:</td>
    <td><%# Eval("Series") %></td>
  </tr>
  <tr>
    <td>Overview:</td>
    <td><%# Eval("Overview") %></td>
  </tr>
  <tr>
    <td>Features:</td>
    <td><%# Eval("Features") %></td>
  </tr>
  <tr>
    <td>Dimensions:</td>
    <td><%# Eval("Dimensions") %></td>
  </tr>
  <tr>
    <td>Finishes:</td>
    <td><%# Eval("Finishes") %></td>
  </tr>
  <tr>
    <td>Thumbnail:</td>
    <td><%# Eval("Thumbnail") %></td>
  </tr>
  <tr>
    <td>Full Size:</td>
    <td><%# Eval("FullSize") %></td>
  </tr>
  <tr>
    <td>Schematic:</td>
    <td><%# Eval("Schematic") %></td>
  </tr>
  <tr>
    <td>Additional Photos:</td>
    <td><%# Eval("AdditionalPhotos") %></td>
  </tr>
  <tr>
    <td>Tech Guides:</td>
    <td><%# Eval("TechGuides") %></td>
  </tr>
  <tr>
    <td>Photometry:</td>
    <td><%# Eval("Photometry") %></td>
  </tr>
  <tr>
    <td>Interior / Exterior?:</td>
    <td><%# Eval("InteriorExterior") %></td>
  </tr>
  <tr>
    <td>Lighting Application:</td>
    <td><%# Eval("LightingApplication") %></td>
  </tr>
  <tr>
    <td>Location:</td>
    <td><%# Eval("Location") %></td>
  </tr>
  <tr>
    <td>Light Source:</td>
    <td><%# Eval("LightSource") %></td>
  </tr>
  <tr>
    <td>Wattage:</td>
    <td><%# Eval("Wattage") %></td>
  </tr>
  <tr>
    <td>Pathway Options:</td>
    <td><%# Eval("PathwayOptions") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />