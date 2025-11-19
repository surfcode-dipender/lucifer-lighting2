<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ResourceListingFilter.ascx.cs" Inherits="CMSWebParts_Lucifer_ResourceListingFilter" %>

<asp:Panel ID="ActiveFiltersWrapper" runat="server" CssClass="filter-flags-wrapper" />

<div class="filter-sets-wrapper-alt alt-check downloads">
    
    <asp:Button ID="ActiveFilterFlagDisabler" runat="server" ClientIDMode="Static" CssClass="ActiveFilterFlagDisabler" />


    <asp:Panel runat="server" ID="LightingApplicationFilterSet" CssClass="filter-set" Visible="False">
        <div class="filterCategory">
            <h5>LIGHTING APPLICATION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApplicationCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
  	</asp:Panel> 
    <asp:Panel runat="server" ID="ProductTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PRODUCT TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ProductCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApertureFamilyDomFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyDomCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApertureFamilyIntFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyIntCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="SurfaceMountFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>SURFACE MOUNT TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="SurfaceMountCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    
        <asp:Panel runat="server" ID="PathwayOptionsFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PATHWAY OPTIONS</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="PathwayOptionsCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>    
    
    
    



</div>