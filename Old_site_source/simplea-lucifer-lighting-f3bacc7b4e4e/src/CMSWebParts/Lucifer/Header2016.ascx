<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Header2016.ascx.cs" Inherits="CMSWebParts_Lucifer_Header2016" %>

<div class="headerWraper">
<div class="logoWrapper">
    <a href="/">
        <img class="logo" src="/LuciferLighting/media/Lucifer-Lighting/Global%20Images/lucifer-logo-dark.png" alt="Lucifer Lighting Logo" title="Lucifer Lighting">
    </a>
</div>
<div class="headerContents">
    <div class="navBar">
        <nav>
            <ul>
                <li><a id="kurt" data-section="Products" href="/Products-By-Category">PRODUCTS</a></li>
                <li><a data-section="Gallery" href="/Gallery">GALLERY</a></li>
                <li><a data-section="Downloads" href="/Downloads">DOWNLOADS</a></li>
                <li><a data-section="Resources" href="/Resources">RESOURCES</a></li>
                <li><a data-section="About-Us" href="/Contact">CONTACT</a></li>
                <li>
            <div class="localize-box">
                <img src="/LuciferLighting/media/Lucifer-Lighting/Global%20Images/header-icons-<%=CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ? "int" : "dom" %>.png" class="logo" usemap="#header_icons_map" />
                <map name="header_icons_map">
                    <area class="localize-option" data-culture="dom" alt="" title="USA/ Canada Products" href="#usa-can" shape="rect" coords="0,0,80,23" style="outline: none;" />
                    <area class="localize-option" data-culture="int" alt="" title="International Products" href="#int" shape="rect" coords="85,0,153,23" style="outline: none;" />
                    <area shape="rect" coords="109,21,153,23" alt="Image Map" style="outline: none;" />
                </map>
            </div>
                </li>
                <li>
            <div class="search-box">
                <input class="form-control" data-bind="value: search.term, valueUpdate: 'afterkeydown'" type="search">
                <a class="search-icon" href="">&nbsp;</a>
            </div>
                    </li>
            </ul>
        </nav>
    </div>
</div>
</div>
<div class="megaMenuWrapper">
    <%--<div class="mega-menu" data-section="Products" data-bind="css: { isVisible: $root.megaMenu.openSection() == 'Products' }">
        <div class="indicator"></div>
        <div>
            <div class="block">
                <div>
                    <ul class="items standalone">
                        <li><a href="/Products-By-Category#recessed" onclick="_gaq.push(['_trackEvent', 'Link- Product Type', 'Clicked', 'Recessed Link in Menu'])">RECESSED</a></li>
                        <li><a href="/Products-By-Category#surface-mount" onclick="_gaq.push(['_trackEvent', 'Link- Product Type', 'Clicked', 'Surface Amount Link in Menu'])">SURFACE MOUNT</a></li>
                    </ul>
                    <ul class="items standalone">
                        <li><a href="/Products-By-Category#pathway-lighting" onclick="_gaq.push(['_trackEvent', 'Link- Product Type', 'Clicked', 'Pathway Lighting Link in Menu'])">PATHWAY LIGHTING</a></li>
                        <li><a href="/Products-By-Category#puk" onclick="_gaq.push(['_trackEvent', 'Link- Product Type', 'Clicked', 'Puk Link in Menu'])">PUK</a></li>
                    </ul>
                    
                </div>
            </div>
        </div>
    </div>--%>
    <div class="mega-menu gallery" data-section="Gallery" data-bind="css: { isVisible: $root.megaMenu.openSection() == 'Gallery' }">
        <div class="indicator"></div>
        <div>
            <div class="block">
                <p class="heading">LIGHTING APPLICATION</p>
                <div>
                    <ul class="items">
                        <li><a href="/Gallery/General">ALL LIGHTING</a></li>
                        <li><a href="/Gallery/High-Ceiling">HIGH CEILING</a></li>
                        <li><a href="/Gallery/Wallwashing">WALLWASHING</a></li>
                        <li><a href="/Gallery/Accent">ACCENT</a></li>
                        <li><a href="/Gallery/Pathway">PATHWAY</a></li>
                    </ul>
                    <ul class="items" style="margin-left:20px;">
                        <li><a href="/Gallery/Cove">COVE</a></li>
                        <li><a href="/Gallery/Display">DISPLAY</a></li>
                        <li><a href="/Gallery/Specialty">SPECIALTY</a></li>
                    </ul>
                </div>
            </div>
            <div class="block" style="margin-left: 50px;">
                <p class="heading">PROJECT TYPE</p>
                <div>
                    <ul class="items">
                        <li><a href="/Gallery/Corporate">CORPORATE</a></li>
                        <li><a href="/Gallery/Hospitality">HOSPITALITY</a></li>
                        <li><a href="/Gallery/Institutional">INSTITUTIONAL</a></li>
                        <li><a href="/Gallery/Retail">RETAIL</a></li>
                        <li><a href="/Gallery/Residential">RESIDENTIAL</a></li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <div class="mega-menu" data-section="Resources" data-bind="css: { isVisible: $root.megaMenu.openSection() == 'Resources' }">
        <div class="indicator"></div>
        <div>
            <div class="block">
                <div>
                    <ul class="items standalone">
                        <li><a href="/Resources/Literature">LITERATURE</a></li>
                        <li><a href="/Resources/Press">PRESS</a></li>
                    </ul>
                    <ul class="items standalone">
                        <li><a href="/Resources/Full-Warranty">FULL WARRANTY</a></li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <div class="mega-menu" data-section="About-Us" data-bind="css: { isVisible: $root.megaMenu.openSection() == 'About-Us' }">
        <div class="indicator"></div>
        <div>
            <div class="block">
                <div>
                    <ul class="items standalone">
                        <li><a href="/Contact">LUCIFER LIGHTING</a></li>
                        <li><a href="/Find-A-Rep">FIND A REP</a></li>
                    </ul>
                    <ul class="items standalone">
                        <li><a href="/About-Us/Trade-Shows">TRADE SHOWS</a></li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
</div>
