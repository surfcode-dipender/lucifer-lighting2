<%@ Control Language="C#" AutoEventWireup="true" Inherits="CMSWebParts_Lucifer_DownloadProductList" CodeFile="~/CMSWebParts/lucifer/DownloadProductList.ascx.cs" %>


<div>
    <div class="row">
        <div class="col-xs-12">
            <div class="border-dotted--blue"></div>
        </div>
    </div>
    <!-- Buttons -->
    <div class="row">
        <div class="col-xs-12">
            <div class="product-download-links">
                <asp:LinkButton CssClass="link--download" ID="btnDownloadSelected" runat="server" OnClick="btnDownloadSelected_Click">DOWNLOAD SELECTED</asp:LinkButton>
                <asp:LinkButton CssClass="link--download" ID="btnDownloadAll" runat="server" OnClick="btnDownloadAll_Click">DOWNLOAD ALL SPEC SHEETS</asp:LinkButton>
                <asp:LinkButton CssClass="link--clear" ID="btnClearAll" runat="server" OnClick="btnClearAll_Click">CLEAR ALL</asp:LinkButton>
            </div>
        </div>
    </div>
    <!-- end -->
    
        <!-- Product download table -->
        <table class="table product-download-table">
            
            <thead>
                <tr>
                    <th class="td-col-1"></th>
                    <th class="td-col-2"></th>
                    <th class="td-col-3">SPEC SHEETS</th>
                    <th class="td-col-4">INSTALL GUIDES</th>
                    <th class="td-col-5">PHOTOMETRY</th>
                </tr>
            </thead>
            
            <tbody>
                <asp:Repeater ID="rptProducts" runat="server" >
                <ItemTemplate>
                    <asp:HiddenField ID="hiddenId" runat="server" Value ='<%#Eval("NodeID").ToString() %>' />
                <tr>
                    
                    <td class="td-col-1">
                            <img src="<%# LuciferImageResizer(Eval("FullSize").ToString(), "38", "38", "crop") %>">
                    </td>
                    <td class="td-col-2">
                        <h2><%#CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ?Eval("ModelNumberInt") : Eval("ModelNumberDom") %></h2>
                        <h5><%#Eval("Description").ToString() %></h5>
                    </td>
                    <td class="td-col-3" data-nodeid="">
                        <asp:CheckBox runat="server" ID="chkSpecSheet" CssClass="download-cb" Checked='<%#downloadSettings[Eval("NodeID").ToString()].SpecSheet %>' Text=" " AutoPostBack="true"  OnCheckedChanged="download_CheckedChanged"/>
                    </td>
                    <td class="td-col-4">
                        <asp:CheckBox runat="server" ID="chkInstallGuides" CssClass="download-cb" Checked='<%#downloadSettings[Eval("NodeID").ToString()].InstallGuides %>' AutoPostBack="true" Text=" " OnCheckedChanged="download_CheckedChanged"/>

                    </td>
                    <td class="td-col-5">
                        <asp:CheckBox runat="server" ID="chkPhotometry" CssClass="download-cb" Checked='<%#downloadSettings[Eval("NodeID").ToString()].Photometry %>' Text=" " AutoPostBack="true" OnCheckedChanged="download_CheckedChanged"/>
                    </td>
                </tr>
                </ItemTemplate>  
                    </asp:Repeater>              
            </tbody>
        </table>
    
    <!-- end -->
</div>
