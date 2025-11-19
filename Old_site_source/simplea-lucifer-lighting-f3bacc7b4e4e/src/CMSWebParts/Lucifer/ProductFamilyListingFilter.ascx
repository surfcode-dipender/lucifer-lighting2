<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductFamilyListingFilter.ascx.cs" Inherits="CMSWebParts_Lucifer_ProductFamilyListingFilter" %>



<asp:Panel ID="ActiveFiltersWrapper" runat="server" Visible="false" CssClass="filter-flags-wrapper" />

<div class="filter-sets-wrapper">
    <asp:HiddenField ID="hdActiveCategoryImageFilter" ClientIDMode="Static" runat="server" />
    <asp:Button ID="ActiveFilterFlagDisabler" runat="server" ClientIDMode="Static" CssClass="ActiveFilterFlagDisabler" />
    <asp:Panel runat="server" ID="TrimShapeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>SHAPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="trimshape">
            <asp:CheckBoxList runat="server" ID="TrimShapeCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="NewFilterSet" CssClass="filter-set">
        <div class="filterCategory ">
            <h5>NEW</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="NewCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="QuickShipSet" CssClass="filter-set">
        <div class="filterCategory ">
            <h5>QUICK SHIP ELIGIBLE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="QuickShipCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LocationFilterSet" CssClass="filter-set">
        <div class="filterCategory ">
            <h5>LOCATION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LocationCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LightingApplicationFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LIGHTING APPLICATION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LightingApplicationCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
  	</asp:Panel> 
    <asp:Panel runat="server" ID="ProductTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PRODUCT TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ProductCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApplicationFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APPLICATION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="application">
            <asp:CheckBoxList runat="server" ID="ApplicationCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
	<asp:Panel runat="server" ID="FlangeTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FLANGE TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="flangetype">
            <asp:CheckBoxList runat="server" ID="FlangeTypeCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="SurfaceMountFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>SURFACE MOUNT TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="SurfaceMountCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LightSourceFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LIGHT SOURCE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="lightsource">
            <asp:CheckBoxList runat="server" ID="LightSourceCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="EnergyFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>ENERGY</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="energy">
            <asp:CheckBoxList runat="server" ID="EnergyCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApertureFamilyDomFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyDomCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ApertureFamilyIntFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>APERTURE FAMILY</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="ApertureFamilyIntCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    
    <asp:Panel runat="server" ID="FixtureDepthDomFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FIXTURE DEPTH</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="FixtureDepthDomCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="FixtureDepthIntFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FITTING DEPTH</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="FixtureDepthIntCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="NumberOfLampsFilterSet" CssClass="filter-set" style="display: none;">
        <div class="filterCategory">
            <h5>NUMBER OF LAMPS</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="NumberLampsCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="LinearConfigFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LINEAR CONFIGURATION</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="LinearConfigCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="PathwayOptionsFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PATHWAY OPTIONS</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="PathwayOptionsCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>    
    <asp:Panel runat="server" ID="PukTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PUK TYPE</h5><div class="expanderBtn"></div>
        </div>
        <div class="filterOptions">
            <asp:CheckBoxList runat="server" ID="PukTypeOptionsCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ConstructionFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>CONSTRUCTION</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="construction">
            <asp:CheckBoxList runat="server" ID="ConstructionOptionsCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="FixtureTypeFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>FIXTURE TYPE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="fixturetype">
            <asp:CheckBoxList runat="server" ID="FixtureTypeCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="RegressFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>LED REGRESS</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="regress">
            <asp:CheckBoxList runat="server" ID="RegressCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="ProfileFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PROFILE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="profile">
            <asp:CheckBoxList runat="server" ID="ProfileCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="FormFactorFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>PROFILE</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="profile">
            <asp:CheckBoxList runat="server" ID="FormFactorCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
	<asp:Panel runat="server" ID="MountingFilterSet" CssClass="filter-set">
        <div class="filterCategory">
            <h5>MOUNTING</h5>
            <div class="expanderBtn"></div>
        </div>
        <div class="filterOptions" data-category="opmounting">
            <asp:CheckBoxList runat="server" ID="MountingCbl" AutoPostBack="False" RepeatLayout="UnorderedList" />
        </div>
    </asp:Panel>
	
</div>

<%--<div class="filter-sets-wrapper downloads-filter">
	<div class="filter-set">
		<div class="new-section filterOptions">
			<ul>
				<li>
					<asp:Checkbox id="cbPhotometryFilter" ClientIDMode="Static" runat="server" /><label for="cbPhotometryFilter">Photometry</label></li>
				<li>
					<asp:Checkbox id="cbInstallationFilter" ClientIDMode="Static" runat="server" /><label for="cbInstallationFilter">Installation Guide</label></li>
				<li>
					<asp:Checkbox id="cbSpecSheetFilter"  ClientIDMode="Static" runat="server" /><label for="cbSpecSheetFilter">Spec Sheet</label></li>
				<li><asp:LinkButton CssClass="link--download" ID="lbDownload" OnClick="lbDownload_Click" runat="server">Download Checked</asp:LinkButton></li>
			</ul>
			<asp:PlaceHolder ID="phNoDownloads" Visible="false" runat="server">
				<p style="padding: 0 1em;">
					<span class="ErrorLabel">There are no downloads available for the combination of product options selected.</span>
				</p>
			</asp:PlaceHolder>
		</div>
	</div>
</div>--%>
<asp:Literal runat="server" id="lPageTitleOverride"></asp:Literal>