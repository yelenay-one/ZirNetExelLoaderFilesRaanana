using CrmEarlyBound;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Collections.Generic;

namespace ZirNetExelLoader
{
    public partial class DriverUpdates : System.Web.UI.Page
    {
        private List<String> errors;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRunUpdate_Click(object sender, EventArgs e)
        {
            errors = new List<String>();
            labelMsg.Text = "";
            updateCostCenters();
            if (errors.Count > 0)
            {
                test.DataSource = errors;
                test.DataBind();
            }
        }

        private void updateCostCenters()
        {
            try
            {
                CrmServiceClient service;
                int countSuccess = 0;
                int countDone = 0;
                EntityCollection result = new EntityCollection();

                try
                {
                    //create new crm service
                    service = Factory.GetCrmService();
                }
                catch (Exception ex)
                {
                    //throw new Exception("Failed to create CrmService, reason: " + ex.Message);
                    throw new Exception("Failed to create CrmService, reason: " + ex.Message);
                }

                QueryExpression queryAcc = new QueryExpression(Account.EntityLogicalName);
                queryAcc.ColumnSet.AddColumns("accountid", "name");
                queryAcc.Criteria.AddCondition("name", ConditionOperator.NotNull);
                
                try
                {
                    result = service.RetrieveMultiple(queryAcc);
                }
                catch (Exception ex)
                {
                    throw new Exception("הבאת נהגים נכשלה : " + ex.Message, ex);
                    //throw new Exception("Failed to retrive data, Error Message: " + ex.Message, ex);
                }
                if (result.Entities.Count > 0)
                {
                    foreach (Entity bse in result.Entities)
                    {
                        Account orgAcc = bse.ToEntity<Account>();

                        //set the key
                        Account updateAcc = new Account();
                        updateAcc.AccountId = orgAcc.AccountId;

                        EntityCollection resultCC = new EntityCollection();

                        QueryExpression queryCC = new QueryExpression(New_costcenter.EntityLogicalName);
                        queryCC.ColumnSet.AddColumns("new_name", "new_status", "new_metaarih", "new_adtaarih");
                        queryCC.Criteria.AddCondition("new_nahag", ConditionOperator.Equal, orgAcc.AccountId.Value);
                        queryCC.AddOrder("new_metaarih", OrderType.Descending);

                        try
                        {
                            resultCC = service.RetrieveMultiple(queryCC);
                            //if missing cost center set 0 in account cost center
                            if (resultCC.Entities.Count > 0)
                            {
                                //if only 1 cost center found change account cost center to be it
                                if (resultCC.Entities.Count == 1)
                                {
                                    New_costcenter cc1 = resultCC.Entities[0].ToEntity< New_costcenter>();
                                    updateAcc.New_CC = cc1.New_name;

                                    cc1.New_status = false;

                                    if (cc1.New_adtaarih != null)
                                    {
                                        cc1.New_adtaarih = null;
                                    }
                                    try
                                    {
                                        service.Update(cc1);
                                    }
                                    catch (Exception ex)
                                    {
                                        //errors.Add(String.Format("Fail to update Cost Center = {0}, Driver = {1} with Error message : {3}", cc1.new_name.ToString(), orgAcc.name.ToString(), ex.Message));
                                        errors.Add(String.Format("עידכון cost center {0}, נהג {1} נכשל מסיבה : {2}", cc1.New_name.ToString(), orgAcc.Name.ToString(), ex.Message));
                                    }
                                }
                                else
                                {
                                    DateTime cdt = DateTime.MinValue;
                                    //if more then one cost center set the latest to account cost center 
                                    //and fix all the rest
                                    foreach (Entity bseCC in resultCC.Entities)
                                    {
                                        New_costcenter ccTemp = bseCC.ToEntity< New_costcenter>();
                                        New_costcenter ccUpdated = new New_costcenter();
                                        ccUpdated.New_costcenterId = ccTemp.New_costcenterId;
                                        if (cdt == DateTime.MinValue)
                                        {
                                            ccUpdated.New_status = false;
                                            ccUpdated.New_adtaarih = null;
                                            

                                            updateAcc.New_CC = ccTemp.New_name;
                                            cdt = ccTemp.New_metaarih.Value;

                                            try
                                            {
                                                service.Update(ccUpdated);
                                            }
                                            catch (Exception ex)
                                            {
                                                //errors.Add(String.Format("Fail to update Cost Center = {0}, Driver = {1} with Error message : {3}", ccTemp.new_name.ToString(), orgAcc.name.ToString(), ex.Message));
                                                errors.Add(String.Format("עידכון cost center {0}, נהג {1} נכשל מסיבה : {2}", ccTemp.New_name.ToString(), orgAcc.Name.ToString(), ex.Message));
                                            }
                                        }
                                        else
                                        {
                                            ccUpdated.New_adtaarih = cdt;
                                            ccUpdated.New_status = true;
                                            try
                                            {
                                                service.Update(ccUpdated);
                                            }
                                            catch (Exception ex)
                                            {
                                                errors.Add(String.Format("עידכון cost center {0}, נהג {1} נכשל מסיבה : {2}", ccTemp.New_name.ToString(), orgAcc.Name.ToString(), ex.Message));
                                            }
                                            cdt = ccTemp.New_metaarih.Value;
                                        }
                                    }//ends foreach (Entity bseCC in resultCC.BusinessEntities)
                                }//ends else
                            }//ends if if (resultCC.Entities.Count > 0)
                            else
                            {
                                updateAcc.New_CC = "";
                            }

                            try
                            {
                                service.Update(updateAcc);
                                countSuccess++;
                            }
                            catch (Exception ex)
                            {
                                errors.Add(String.Format("עידכון נהג {0} נכשל שגיאה: {1}", orgAcc.Name.ToString(), ex.Message));
                            }
                        }//ends try
                        catch (Exception ex)
                        {
                            //throw new Exception("Failed to retrive data, Error Message: " + ex.Message, ex);
                            errors.Add(String.Format("התוכנית נתקלה בשגיאה {0}", ex.Message));
                        }

                        countDone++;
                        double updateStatus = ((double)countDone / (double)result.Entities.Count) * 100;
                    }
                    labelMsg.Text = String.Format("התוכנית עידכנה בהצלחה {0} cost centers", countSuccess);
                  //  MessageBox.Show(String.Format("Finished updating {0} account", countSuccess));
                }
                else
                {
                    throw new Exception("לא נמצאו נהגים");
                }

            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    errors.Add(ex.Message + " : " + ex.Message);
                }
                else
                {
                    errors.Add(ex.Message);
                }
                //  throw;
            }

        }
    }
}
