using System;
using System.Globalization;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class MenuManagement : System.Web.UI.Page
    {
        int? EditingItemId
        {
            get => ViewState["EditingItemId"] as int?;
            set => ViewState["EditingItemId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;

            if (!IsPostBack)
            {
                LoadCategories();
                BindItems();
            }
        }

        void LoadCategories()
        {
            try
            {
                ddlCategory.Items.Clear();
                var cats = DatabaseHelper.GetCategories();
                foreach (System.Data.DataRow r in cats.Rows)
                    ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem(r["Name"].ToString(), r["CategoryID"].ToString()));
            }
            catch (Exception ex) { Logger.LogError("Account.MenuManagement.LoadCategories", ex); }
        }

        void BindItems()
        {
            try
            {
                var dt = DatabaseHelper.GetAllMenuItemsForManager();
                rptItems.DataSource = dt;
                rptItems.DataBind();
                lblCount.Text = dt.Rows.Count.ToString();
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.MenuManagement.BindItems", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "The menu list is temporarily unavailable.";
            }
        }

        void ClearForm()
        {
            EditingItemId = null;
            txtName.Text = ""; txtDescription.Text = ""; txtPrice.Text = "";
            txtStock.Text = ""; txtMinStock.Text = "5"; chkAvailable.Checked = true;
            if (ddlCategory.Items.Count > 0) ddlCategory.SelectedIndex = 0;
            lblFormTitle.Text = "Add a new item";
            btnSave.Text = "Add item";
            btnCancelEdit.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return; // only the RequiredFieldValidators remain - safe, culture-independent

            lblMessage.Visible = false;

            if (!TryParsePrice(txtPrice.Text, out decimal price) || price <= 0 || price > 99999)
            {
                ShowError("Enter a valid price between R0.01 and R99,999 (e.g. 45.00).");
                return;
            }
            if (!int.TryParse(txtStock.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock) || stock < 0)
            {
                ShowError("Stock quantity must be a whole number of 0 or more.");
                return;
            }
            if (!int.TryParse(txtMinStock.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int minStock) || minStock < 0)
            {
                ShowError("Low-stock threshold must be a whole number of 0 or more.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Please enter an item name.");
                return;
            }

            try
            {
                int categoryId = int.Parse(ddlCategory.SelectedValue, CultureInfo.InvariantCulture);

                if (EditingItemId.HasValue)
                {
                    DatabaseHelper.UpdateMenuItem(EditingItemId.Value, txtName.Text.Trim(), txtDescription.Text.Trim(),
                        price, categoryId, stock, minStock, chkAvailable.Checked);
                    lblMessage.Text = $"\"{txtName.Text.Trim()}\" was updated.";
                }
                else
                {
                    DatabaseHelper.AddMenuItem(txtName.Text.Trim(), txtDescription.Text.Trim(),
                        price, categoryId, stock, minStock, chkAvailable.Checked);
                    lblMessage.Text = $"\"{txtName.Text.Trim()}\" was added to the menu.";
                }

                lblMessage.Visible = true;
                lblMessage.CssClass = "alert alert-success";
                ClearForm();
                BindItems();
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.MenuManagement.btnSave_Click", ex);
                ShowError("We couldn't save that item just now. Please try again shortly.");
            }
        }

        void ShowError(string message)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "alert alert-danger";
            lblMessage.Text = message;
        }

        // The server's regional/culture settings may expect "," as a decimal
        // separator (e.g. en-ZA) while the form's placeholder and every
        // manager will naturally type "45.00" with a period. Rather than
        // depending on ASP.NET's culture-sensitive RangeValidator (which is
        // what caused the earlier crash regardless of Type="Currency" or
        // "Double"), this tries every reasonable interpretation of the input.
        static bool TryParsePrice(string text, out decimal value)
        {
            text = (text ?? "").Trim();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)) return true;
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)) return true;
            if (decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value)) return true;
            value = 0;
            return false;
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void rptItems_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int itemId = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Delete")
            {
                try
                {
                    bool deleted = DatabaseHelper.DeleteMenuItem(itemId);
                    lblMessage.Visible = true;
                    if (deleted)
                    {
                        lblMessage.CssClass = "alert alert-success";
                        lblMessage.Text = "Item deleted.";
                    }
                    else
                    {
                        // FK violation \u2014 the item has order history and can't
                        // be removed without breaking past orders' records.
                        DatabaseHelper.SetMenuItemAvailability(itemId, false);
                        lblMessage.CssClass = "alert alert-danger";
                        lblMessage.Text = "This item has order history and can't be deleted, so it was marked Unavailable instead.";
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError("Account.MenuManagement.Delete", ex);
                    lblMessage.Visible = true;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Text = "We couldn't delete that item right now.";
                }
                BindItems();
            }
            else if (e.CommandName == "Edit")
            {
                try
                {
                    var dt = DatabaseHelper.GetAllMenuItemsForManager();
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        if ((int)row["ItemID"] == itemId)
                        {
                            EditingItemId = itemId;
                            txtName.Text = row["Name"].ToString();
                            txtDescription.Text = row["Description"].ToString();
                            txtPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.00", CultureInfo.InvariantCulture);
                            txtStock.Text = row["StockQty"].ToString();
                            txtMinStock.Text = row["MinStockQty"].ToString();
                            chkAvailable.Checked = (bool)row["IsAvailable"];
                            ddlCategory.SelectedValue = row["CategoryID"].ToString();
                            lblFormTitle.Text = "Editing \"" + row["Name"] + "\"";
                            btnSave.Text = "Save changes";
                            btnCancelEdit.Visible = true;
                            break;
                        }
                    }
                }
                catch (Exception ex) { Logger.LogError("Account.MenuManagement.Edit", ex); }
            }
        }
    }
}
