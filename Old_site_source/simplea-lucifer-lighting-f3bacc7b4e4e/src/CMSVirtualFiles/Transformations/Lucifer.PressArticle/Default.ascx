<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>Title:</td>
    <td><%# Eval("Title") %></td>
  </tr>
  <tr>
    <td>Magazine Name:</td>
    <td><%# Eval("Name") %></td>
  </tr>
  <tr>
    <td>Date:</td>
    <td><%# Eval("Date") %></td>
  </tr>
  <tr>
    <td>Details link text:</td>
    <td><%# Eval("LinkText") %></td>
  </tr>
  <tr>
    <td>Details Link:</td>
    <td><%# Eval("Link") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />