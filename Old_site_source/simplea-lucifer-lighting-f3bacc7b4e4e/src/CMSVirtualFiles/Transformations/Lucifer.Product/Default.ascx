<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Model Number:</td>
    <td><%# Eval("ModelNumber") %></td>
  </tr>
  <tr>
    <td>Description:</td>
    <td><%# Eval("Description") %></td>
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
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />