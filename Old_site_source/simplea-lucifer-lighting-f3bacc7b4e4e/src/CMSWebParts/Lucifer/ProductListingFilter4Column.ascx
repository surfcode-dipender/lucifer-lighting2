<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductListingFilter.ascx.cs" Inherits="CMSWebParts_Lucifer_ProductListingFilter" %>

<h3 class="underline--solid-grey">FILTER BY</h3>

<asp:Panel ID="ActiveFiltersWrapper" runat="server" CssClass="filter-flags-wrapper" Visible="False" />

<div class="filter-sets-wrapper">

    <h5 style="margin-top: 66px;">FEATURED</h5>
    <asp:Panel runat="server" ID="NewFilterSet" CssClass="filter-set">
        <div class="filterCategory ">
            <h5>NEW</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="NewCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="QuickShipSet" CssClass="filter-set quick-ship-filter">
        <div class="filterCategory ">
            <h5>QUICK SHIP ELIGIBLE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="QuickShipCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>

    <h5 style="margin-top: 25px;">FUNCTION</h5>
    <asp:Panel runat="server" ID="LocationFilterSet" CssClass="filter-set location-filter">
        <div class="filterCategory ">
            <h5>LOCATION</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LocationCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>


    <asp:Panel runat="server" ID="ProductTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PRODUCT TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ProductCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LightingApplicationFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LIGHTING APPLICATION</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApplicationCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>

    </asp:Panel>



    <h5 style="margin-top: 25px;">PRODUCT</h5>
    <asp:Panel runat="server" ID="RecessedTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>RECESSED TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="RecessedTypeCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="SurfaceMountFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>SURFACE MOUNT TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="SurfaceMountCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>

    <asp:Panel runat="server" ID="ApertureFamilyDomFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyDomCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApertureFamilyIntFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyIntCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="TrimShapeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5><%= CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? "BEZEL" : "TRIM" %> SHAPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="TrimShapeCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="FixtureDepthDomFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FIXTURE DEPTH</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="FixtureDepthDomCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="FixtureDepthIntFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FITTING DEPTH</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="FixtureDepthIntCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="NumberOfLampsFilterSet" CssClass="filter-set" Style="display: none;">
        <div class="filterCategory">
            <h5>NUMBER OF LAMPS</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="NumberLampsCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LinearConfigFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LINEAR CONFIGURATION</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LinearConfigCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="PathwayOptionsFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PATHWAY OPTIONS</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="PathwayOptionsCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="PukTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PUK TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="PukTypeOptionsCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ConstructionFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>CONSTRUCTION</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ConstructionOptionsCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>



    <h5 style="margin-top: 25px;">LIGHTSOURCE</h5>
    <asp:Panel runat="server" ID="LightSourceFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LIGHT SOURCE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LightSourceCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="EnergyFilterSet" CssClass="filter-set" Visible="false">
        <div class="filterCategory">
            <h5>ENERGY</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="EnergyCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>


    <asp:Button ID="ActiveFilterFlagDisabler" runat="server" ClientIDMode="Static" CssClass="ActiveFilterFlagDisabler" Visible="False" />



</div>
<asp:Literal runat="server" ID="lPageTitleOverride" Visible="False"></asp:Literal>