<%@ Control Language="C#" AutoEventWireup="true" CodeFile="JobListingFilter.ascx.cs" Inherits="CMSWebParts_Lucifer_JobListingFilter" %>

<h3 class="underline--dotted-blue">FILTER BY</h3>

<asp:Panel ID="ActiveFiltersWrapper" runat="server" CssClass="filter-flags-wrapper" />

<div class="filter-sets-wrapper">
    
    <asp:Button ID="ActiveFilterFlagDisabler" runat="server" ClientIDMode="Static" CssClass="ActiveFilterFlagDisabler" />
    
    <asp:Panel runat="server" ID="JobTypeFilterSet" CssClass="filter-set open">
        <div class="filterCategory">
            <h5>JOB FUNCTION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="JobCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>

</div>