<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><table>
  <tr>
    <td>State / Province:</td>
    <td><%# Eval("StateProvince") %></td>
  </tr>
  <tr>
    <td>Rep Name:</td>
    <td><%# Eval("RepName") %></td>
  </tr>
  <tr>
    <td>Full Address:</td>
    <td><%# Eval("Address") %></td>
  </tr>
  <tr>
    <td>Phone:</td>
    <td><%# Eval("Phone") %></td>
  </tr>
  <tr>
    <td>Fax:</td>
    <td><%# Eval("Fax") %></td>
  </tr>
  <tr>
    <td>Email:</td>
    <td><%# Eval("Email") %></td>
  </tr>
  <tr>
    <td>Created by:</td>
    <td><%# Eval("ItemCreatedBy") %></td>
  </tr>
  <tr>
    <td>Created when:</td>
    <td><%# Eval("ItemCreatedWhen") %></td>
  </tr>
  <tr>
    <td>Modified by:</td>
    <td><%# Eval("ItemModifiedBy") %></td>
  </tr>
  <tr>
    <td>Modified when:</td>
    <td><%# Eval("ItemModifiedWhen") %></td>
  </tr>
  <tr>
    <td>Order:</td>
    <td><%# Eval("ItemOrder") %></td>
  </tr>
  <tr>
    <td>GUID:</td>
    <td><%# Eval("ItemGUID") %></td>
  </tr>
</table>
<cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />