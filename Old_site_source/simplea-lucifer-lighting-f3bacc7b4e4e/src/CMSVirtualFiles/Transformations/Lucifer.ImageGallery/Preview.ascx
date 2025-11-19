<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Project Name:</td>
    <td><%# Eval("Name") %></td>
  </tr>
  <tr>
    <td>Location:</td>
    <td><%# Eval("Location") %></td>
  </tr>
  <tr>
    <td>Architecture:</td>
    <td><%# Eval("Architecture") %></td>
  </tr>
  <tr>
    <td>Interior / Exterior?:</td>
    <td><%# Eval("InteriorExterior") %></td>
  </tr>
  <tr>
    <td>Project Type:</td>
    <td><%# Eval("ProjectType") %></td>
  </tr>
  <tr>
    <td>Project Subtype:</td>
    <td><%# Eval("ProjectSubtype") %></td>
  </tr>
  <tr>
    <td>Lighting Application:</td>
    <td><%# Eval("LightingApplication") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />