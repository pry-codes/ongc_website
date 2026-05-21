using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;

namespace ongc_webapp
{
    public partial class Indexing : System.Web.UI.Page
    {
        private string connString = ConfigurationManager.ConnectionStrings["PostgresConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cleaned: No longer loading or pulling distinct lists for suggestions
                BindDynamicVaultData();
            }
        }

        // Fires instantly when a user types and pauses/presses Enter in any box
        protected void FilterTriggered(object sender, EventArgs e)
        {
            BindDynamicVaultData();

            // Keeps focus inside the active text box so typing isn't interrupted
            Control activeControl = sender as Control;
            if (activeControl != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "MaintainActiveFocus",
                    $"setTimeout(function() {{ var el = document.getElementById('{activeControl.ClientID}'); if(el) {{ el.focus(); var val = el.value; el.value = ''; el.value = val; }} }}, 50);", true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindDynamicVaultData();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            txtDepartment.Text = string.Empty;
            txtYear.Text = string.Empty;
            ddlDocType.SelectedIndex = 0;

            foreach (ListItem item in cblRegions.Items)
            {
                item.Selected = false;
            }

            BindDynamicVaultData();
        }

        private void BindDynamicVaultData()
        {
            List<string> selectedCircles = new List<string>();
            foreach (ListItem item in cblRegions.Items)
            {
                if (item.Selected)
                {
                    selectedCircles.Add(item.Value);
                }
            }

            string query = @"SELECT index_id, file_name, region, upload_date, upload_time, 
                             doc_type, department, employee_assigned, project_name, uploader_identity 
                             FROM public.indexed_documents WHERE 1=1";

            if (selectedCircles.Count > 0)
                query += " AND region = ANY(@Circles)";

            if (!string.IsNullOrEmpty(ddlDocType.SelectedValue))
                query += " AND doc_type = @DocType";

            if (!string.IsNullOrWhiteSpace(txtDepartment.Text))
                query += " AND LOWER(department) LIKE @Department";

            if (!string.IsNullOrWhiteSpace(txtYear.Text))
                query += " AND upload_year = @UploadYear";

            if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                query += @" AND (LOWER(file_name) LIKE @Term 
                            OR LOWER(employee_assigned) LIKE @Term 
                            OR LOWER(project_name) LIKE @Term 
                            OR LOWER(uploader_identity) LIKE @Term 
                            OR @RawTerm = ANY(metadata_tags))";
            }

            query += " ORDER BY upload_date DESC, upload_time DESC";

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    if (selectedCircles.Count > 0)
                        cmd.Parameters.AddWithValue("Circles", selectedCircles.ToArray());

                    if (!string.IsNullOrEmpty(ddlDocType.SelectedValue))
                        cmd.Parameters.AddWithValue("DocType", ddlDocType.SelectedValue);

                    if (!string.IsNullOrWhiteSpace(txtDepartment.Text))
                        cmd.Parameters.AddWithValue("Department", "%" + txtDepartment.Text.Trim().ToLower() + "%");

                    if (!string.IsNullOrWhiteSpace(txtYear.Text))
                    {
                        int parsedYear;
                        if (int.TryParse(txtYear.Text.Trim(), out parsedYear))
                        {
                            cmd.Parameters.AddWithValue("UploadYear", parsedYear);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("UploadYear", 0);
                        }
                    }

                    if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                    {
                        string cleanTerm = txtSearch.Text.Trim().ToLower();
                        cmd.Parameters.AddWithValue("Term", "%" + cleanTerm + "%");
                        cmd.Parameters.AddWithValue("RawTerm", cleanTerm);
                    }

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvDocuments.DataSource = dt;
                        gvDocuments.DataBind();
                    }
                }
            }
        }
    }
}