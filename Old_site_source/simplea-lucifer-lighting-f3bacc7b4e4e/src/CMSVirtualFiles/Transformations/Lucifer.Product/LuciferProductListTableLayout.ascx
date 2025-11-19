<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMS.Controls.CMSTransformation" %><%@ Register TagPrefix="cms" Namespace="CMS.Controls" Assembly="CMS.Controls" %>
<%@ Register TagPrefix="cc1" Namespace="CMS.Controls" Assembly="CMS.Controls" %><tr>
  <td class="td-col-0" style="padding-left:0;">
    <a class="thumb" href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
      <img src="<%# LuciferImageResizer(Eval<string>("FullSize"), "78", "78", "crop") %>" style="border:solid 8px #fff;"/>
    </a>
  </td>
  <td class="td-col-1">
    <h2>
      <a href="<%# LuciferCultureAgnostic(GetDocumentUrl()) %>">
        <%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? Eval("ModelNumberInt") : Eval("ModelNumberDom") %>
      </a>
    </h2>
    <h5><%# Eval("Description") %></h5>
    <small>
      <%# CMSContext.CurrentUser.PreferredCultureCode == "en-US" && Eval("SpecSheetDom") != "" ? "<a class='link--grey' target='_blank' href='" + Eval("SpecSheetDom") + "'>Download Spec Sheet</a>" : "" %>
      <%# CMSContext.CurrentUser.PreferredCultureCode == "en-GB" && Eval("SpecSheetInt") != "" ? "<a class='link--grey' target='_blank' href='" + Eval("SpecSheetInt") + "'>Download Spec Sheet</a>" : "" %>
    </small>
  </td>
  <td class="td-col-2"><%# Eval("LumensWatts") %></td>
  <td class="td-col-3"><%# Eval("Dimensions") %></td>
  <td class="td-col-4"><%# Eval("BeamAngle") %></td>
</tr><cc1:CMSEditModeButtonEditDelete runat="server" id="btnEditDeleteAutoInsert" Path='<%# Eval("NodeAliasPath") %>' AddedAutomatically="True" EnableByParent="True"   />