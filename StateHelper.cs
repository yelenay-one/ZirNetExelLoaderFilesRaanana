using System.Web.UI;
using System.Web.UI.WebControls;


namespace Import.ImportCommon
{
    internal class ViewStateForEveryOne : System.Web.UI.Page
    {
        internal void SaveState(Page pageName, bool saveNest)
        {
            SaveControlsState(pageName.Controls, saveNest);
        }

        private void SaveControlsState(ControlCollection controls, bool saveNest)
        {
            foreach (Control control in controls)
            {
                if (control is TextBox)
                {
                    ViewState[control.ID] = ((TextBox)control).Text;
                }

                if (control is FileUpload)
                {
                    ViewState[control.ID] =  System.IO.Path.GetFullPath(((FileUpload)control).FileName);                    
                }

                if (control is DropDownList)
                {
                    ViewState[control.ID] = ((DropDownList)control).Items;
                    ViewState["SelectedItem"] = ((DropDownList)control).SelectedValue;
                }

                // nested controls
                //if (control.Controls != null)
                //{
                //    SaveControlsState(control.Controls, true);                  
                //}
            }
        }

        internal void RestoreState(Page pageName, bool restoreNest)
        {
            RestoreControlsState(pageName.Controls, restoreNest);    
        }

        private void RestoreControlsState(ControlCollection controls, bool restoreNest)
        {
            foreach (Control control in controls)
            {
                if (control is TextBox)
                {
                    if (ViewState[control.ID] != null)
                        ((TextBox)control).Text = (string)ViewState[control.ID];
                }

                // uoload file name cannot be set!?
                //if (control is FileUpload)
                //{
                //    if (ViewState[control.ID] != null)
                //        ((FileUpload)control). = (System.IO.Path)ViewState[control.ID];
                //}

                if (control is DropDownList)
                {
                    if (ViewState[control.ID] != null)
                    {
                        ((DropDownList)control).DataSource = ViewState[control.ID];
                        ((DropDownList)control).DataBind();
                    }

                    if (ViewState["SelectedItem"] != null)
                        ((DropDownList)control).SelectedValue = (string)ViewState["SelectedItem"];
                }

                // nested controls
                //if (control.Controls != null)
                //{
                //    RestoreControlsState(control.Controls, true);                  
                //}
            }
        }
    
    
    }
}