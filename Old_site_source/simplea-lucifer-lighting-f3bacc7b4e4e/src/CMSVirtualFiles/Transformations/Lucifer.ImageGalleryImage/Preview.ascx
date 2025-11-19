<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Thumbnail:</td>
    <td><%# Eval("Thumbnail") %></td>
  </tr>
  <tr>
    <td>Full Size:</td>
    <td><%# Eval("FullSize") %></td>
  </tr>
  <tr>
    <td>Product Tags:</td>
    <td><%# Eval("ProductTags") %></td>
  </tr>
  <tr>
    <td>Photo Credit:</td>
    <td><%# Eval("PhotoCredit") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />