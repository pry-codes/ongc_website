using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ongc_webapp
{
    public partial class UploadAsset : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblUploadMsg.Text = "";
            }
        }

        protected void btnIngestSubmit_Click(object sender, EventArgs e)
        {
            // Reset message field status states
            lblUploadMsg.Text = "";
            lblUploadMsg.ForeColor = System.Drawing.Color.Red;

            // 1. Validation Checks
            if (string.IsNullOrEmpty(ddlUploadRegion.SelectedValue))
            {
                lblUploadMsg.Text = "Please specify a target operational region.";
                return;
            }

            if (string.IsNullOrEmpty(ddlUploadDept.SelectedValue))
            {
                lblUploadMsg.Text = "Please select a workflow asset processing department.";
                return;
            }

            if (string.IsNullOrEmpty(ddlUploadProject.SelectedValue))
            {
                lblUploadMsg.Text = "Please link this document file record to an existing project target portfolio.";
                return;
            }

            if (!fileVaultUpload.HasFile)
            {
                lblUploadMsg.Text = "No file stream payload detected. Choose an enterprise record file to complete upload workflow execution context.";
                return;
            }

            try
            {
                // 2. Perform File Target Ingestion Simulation
                string uploadedFileName = Path.GetFileName(fileVaultUpload.FileName);
                string workspaceTargetStorageDir = Server.MapPath("~/VaultStorage/");

                // Ensure workspace system tracking folders exist on directory paths
                if (!Directory.Exists(workspaceTargetStorageDir))
                {
                    Directory.CreateDirectory(workspaceTargetStorageDir);
                }

                // Append local disk assets mapping structure metadata configurations
                string localFileSystemDestPath = Path.Combine(workspaceTargetStorageDir, uploadedFileName);
                fileVaultUpload.SaveAs(localFileSystemDestPath);

                // 3. Output success results back to the layout engine safely
                lblUploadMsg.ForeColor = System.Drawing.Color.Green;
                lblUploadMsg.Text = $"Success! Asset file safely cataloged. Registered processing region context parameters maps: {ddlUploadRegion.SelectedValue} Context Strategy Layer Profile.";
            }
            catch (Exception ex)
            {
                lblUploadMsg.Text = $"System Upload Fail Error Tracking Reference Log: {ex.Message}";
            }
        }
    }
}