<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Name:</td>
    <td><%# Eval("Name") %></td>
  </tr>
  <tr>
    <td>Category:</td>
    <td><%# Eval("Category") %></td>
  </tr>
  <tr>
    <td>Thumbnail:</td>
    <td><%# Eval("Thumbnail") %></td>
  </tr>
  <tr>
    <td>Resource Asset:</td>
    <td><%# Eval("ResourceAsset") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />