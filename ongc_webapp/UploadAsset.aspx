<%@ Page Title="Execute Ingestion Transaction" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UploadAsset.aspx.cs" Inherits="ongc_webapp.UploadAsset" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        body { background-color: #f4f6f9; }
        .filter-label { font-size: 0.75rem; font-weight: 700; color: #475569; text-transform: uppercase; margin-bottom: 5px; display: block; letter-spacing: 0.5px; }
        .ingestion-card { border-radius: 8px; border-top: 4px solid #7a0616 !important; background-color: #ffffff; }
        .btn-ingest-submit { background-color: #7a0616; border: none; transition: background-color 0.2s ease; }
        .btn-ingest-submit:hover { background-color: #5e0410; }
    </style>

    <div class="container py-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card p-4 shadow-sm ingestion-card">
                    <h3 class="mb-4 text-dark fw-bold">Upload New Document Asset</h3>

                    <div class="mb-3">
                        <label class="filter-label">Select Region</label>
                        <asp:DropDownList ID="ddlUploadRegion" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select Region --" Value="" />
                            <asp:ListItem Text="Eastern Region" Value="Eastern" />
                            <asp:ListItem Text="Western Region" Value="Western" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="filter-label">Select Department</label>
                        <asp:DropDownList ID="ddlUploadDept" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select Department --" Value="" />
                            <asp:ListItem Text="Exploration" Value="Exploration" />
                            <asp:ListItem Text="Logistics" Value="Logistics" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="filter-label">Select Project</label>
                        <asp:DropDownList ID="ddlUploadProject" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select Project --" Value="" />
                            <asp:ListItem Text="Asset Management" Value="Asset" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="filter-label">Document Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Enter file details..."></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="filter-label">Choose File</label>
                        <asp:FileUpload ID="fileVaultUpload" runat="server" CssClass="form-control" />
                    </div>

                    <asp:Button ID="btnIngestSubmit" runat="server" Text="Upload Asset" OnClick="btnIngestSubmit_Click" CssClass="btn btn-primary btn-ingest-submit w-100 text-white fw-bold py-2 mt-2" />

                    <div class="mt-3 text-center">
                        <asp:Label ID="lblUploadMsg" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>