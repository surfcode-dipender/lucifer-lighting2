<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProjectListingFilter.ascx.cs" Inherits="CMSWebParts_Lucifer_ProjectListingFilter" %>

<h3 class="underline--dotted-blue">FILTER BY</h3>

<asp:Panel ID="ActiveFiltersWrapper" runat="server" CssClass="filter-flags-wrapper" />

<div class="filter-sets-wrapper">
    
    <asp:Button ID="ActiveFilterFlagDisabler" runat="server" ClientIDMode="Static" CssClass="ActiveFilterFlagDisabler" />
    
    <asp:Panel runat="server" ID="ProjectTypeFilterSet" CssClass="filter-set open">
        <div class="filterCategory">
            <h5>PROJECT TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ProjectCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>

</div>