using CrmEarlyBound;
using Import.ImportCommon;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ZirNetExelLoader
{
    public class DorAlonInvoiceCreator : IDisposable
    {
        SystemUser currentUser;
        string defaultUnitGuid;
        decimal collectZikuyMaam = 0;
        public DorAlonInvoiceCreator()
        {
            defaultUnitGuid = Factory.DefaultHelper("uom");
        }

        CultureInfo provider = new CultureInfo("he-IL");
        public SortedDictionary<string, string> invoiceContent = new SortedDictionary<string, string>();
        internal SortedDictionary<string, string> DorAlon(string invoiceType, ExcelFileReader excelProection1, string hasbonitName, string additionalParam, int startRow, EntityCollection providers , SystemUser Owner )
        {
            using (CrmServiceClient service = Factory.GetCrmService())
            {
                DateTime taarihHishbonitDate = new DateTime();
                string taarihHishbonitStr = excelProection1.WholeDataSet.Tables[0].Rows[0]["תאריך מועד"].ToString();

                taarihHishbonitDate = Convert.ToDateTime(taarihHishbonitStr); ;
                New_Sapakim new_sapak = Factory.Providers(providers, invoiceType);
                //check if invoice with the number exists for this provider
                SortedDictionary<string, string> invoiceParams = new SortedDictionary<string, string>();
                invoiceParams.Add("new_misparheshbonit", hasbonitName);
                invoiceParams.Add("new_sapak", new_sapak.Id.ToString());

                if (Factory.IfEntityExistsMultiParams(service, Invoice.EntityLogicalName, invoiceParams))
                {
                    ////prepere info for log file
                    invoiceContent.Add(hasbonitName, " קליטת חשבונית מספר " + hasbonitName + " נכשלה , חשבונית עם מספר זהה קיימת לספק " + new_sapak.New_name + " .במערכת");
                    //invoicesUnloaded++;
                    //  throw new Exception( "Invoice N " + hasbonitName + " already exists.");
                    return invoiceContent;
                }
                Guid invoiceId = CreateInvoice(new_sapak.Id, hasbonitName, Owner, taarihHishbonitDate, service);
                decimal maam = 0.0M;
                //fit maam to period
                if (taarihHishbonitDate != null && taarihHishbonitDate != DateTime.MinValue)
                    maam = MaamValueOfPeriod(service, taarihHishbonitDate);
                List<InvoiceDetailsDataForDorAlon> invoiceDetails = new List<InvoiceDetailsDataForDorAlon>();
                foreach (DataRow row in excelProection1.WholeDataSet.Tables[0].Rows)
                {
                    InvoiceDetailsDataForDorAlon invoiceDetail = SetinvoiceDetailData(row, additionalParam, taarihHishbonitDate, maam);
                    invoiceDetails.Add(invoiceDetail);
                }

                foreach (var invoiceDetail in invoiceDetails)
                {
                    CreateInvoiceDetail(invoiceDetail, service, hasbonitName, taarihHishbonitDate, additionalParam, invoiceId);
                }





            }
            return invoiceContent;
        }




        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        #region IDisposable Members

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private Component component = new Component();
        private bool disposed = false;
        private void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!this.disposed)
            {
                if (disposing)
                {
                    // Dispose managed resources.
                    component.Dispose();
                }


                // Note disposing has been done.
                disposed = true;

            }
        }


        #endregion
        #endregion

        public void CreateInvoiceDetail(InvoiceDetailsDataForDorAlon invoiceDetailData, CrmServiceClient service, string invoiceNumber, DateTime taarihHishbonitDate, string productName,
            Guid invoiceId)
        {


            string carId = null;
            DateTime taarihTipul = invoiceDetailData.BuyDate;
            SortedDictionary<string, string> invoiceParams = null;
            Account driverOfX_period = new Account();
            New_costcenter costcenterOfX_period = new New_costcenter();
            DateTime hasbonitDate = DateTime.MinValue;
            decimal kilometrag = 0;
            New_Hashala hasalaEntity = null;
            New_Hatima hatimaEntity = null;

            string carN = Factory.LicensePlateCorrector(invoiceDetailData.CarNum);
            Entity invoiceDetail = new Entity("invoicedetail");
            if (carN != "0")
            {
               
                invoiceParams = new SortedDictionary<string, string>();
                invoiceParams.Add("new_name", carN);
                EntityCollection car = Factory.BusinessEntityByAttribute(service, New_KartisRehev.EntityLogicalName, invoiceParams);
                if (car != null && car.Entities.Count > 0)
                {
                    New_KartisRehev entity = car.Entities[0].ToEntity<New_KartisRehev>();
                    if(carN == "60282902")
                    {
                        var t = 1;
                    }
                    invoiceDetail["new_rehev"] = new EntityReference("new_kartisrehev", entity.New_KartisRehevId.Value);

                    //carID
                    carId = entity.New_KartisRehevId.Value.ToString();
                    //kilometrag
                    if (entity.New_kilometers != null) kilometrag = entity.New_kilometers.Value;
                    else kilometrag = 0;
                }
                else
                {
                    //we need try for case of key duplication
                    try
                    {
                        //prepare info for log file
                        invoiceContent.Add(invoiceNumber + "_" + carN, " קליטת חשבונית מספר  " + invoiceNumber + " ' נכשלה מהסיבה הבאה: ישנה בעיה בנתוני רכב מספר " + carN);
                    }
                    catch (Exception) { }
                    //skip forward
                    return;
                }

                invoiceDetail["new_taarihtipul"] = taarihTipul;// taarihHishbonitDate;
                hasbonitDate = taarihTipul;
                //find driver of X-Period and cost center       
                string driverGuid = GetDriverOfX_period(service, carId, taarihTipul.ToString(), out hasalaEntity, out hatimaEntity);

                if (!String.IsNullOrEmpty(driverGuid))
                {
                    invoiceParams = null;
                    invoiceParams = new SortedDictionary<string, string>();
                    invoiceParams.Add("accountid", driverGuid);
                    EntityCollection driver = Factory.BusinessEntityByAttribute(service, Account.EntityLogicalName, invoiceParams);
                    if (driver.Entities.Count > 0)
                    {
                        driverOfX_period = driver.Entities[0].ToEntity<Account>();

                        if (driverOfX_period != null)
                        {
                            invoiceDetail["new_naagbehashala"] = new EntityReference("account", driverOfX_period.AccountId.Value);

                            if (hatimaEntity != null)
                            {
                                invoiceDetail["new_hatima"] = new EntityReference("new_hatima", hatimaEntity.New_HatimaId.Value);

                            }
                            else if (hasalaEntity != null)
                            {
                                invoiceDetail["new_hashhala"] = new EntityReference("new_hashala", hasalaEntity.New_HashalaId.Value);

                            }
                            else
                            {
                                try
                                {
                                    //prepare info for log file
                                    invoiceContent.Add(invoiceNumber + "_" + carN, " בקליטת חשבונית מספר  " + invoiceNumber + " ' לא נמצאה חתימה \\ השאלה לרכב מספר  " + carN);
                                }
                                catch (Exception) { }
                            }

                            invoiceDetail["new_shemhanaag"] = driverOfX_period.New_ShemPrati + " " + driverOfX_period.New_ShemMishpaha;

                            //invoiceDetail.New_zakay = new CrmBoolean();
                            if (driverOfX_period.New_Zakay != null)
                                invoiceDetail["new_zakay"] = driverOfX_period.New_Zakay.Value;
                            else
                                invoiceDetail["new_zakay"] = false;
                            //find cost center of x-period for current driver
                            invoiceParams = null;
                            invoiceParams = new SortedDictionary<string, string>();
                            invoiceParams.Add("new_nahag", driverGuid);

                            Entity cc = Factory.SpecifyOFPeriod_OfAttr(service, "new_costcenter", taarihTipul.ToString(), invoiceParams, "new_metaarih", OrderType.Descending);
                            if (cc != null)
                            {
                                costcenterOfX_period = cc.ToEntity<New_costcenter>();
                                invoiceDetail["new_costcenter"] = costcenterOfX_period.New_name;
                            }
                        }
                        else
                        {
                            try
                            {
                                //prepare info for log file
                                invoiceContent.Add(invoiceNumber + "_" + carN, " בקליטת חשבונית מספר  " + invoiceNumber + " ' לא נמצא נהג לרכב מספר " + carN);
                            }
                            catch (Exception) { }
                        }
                    }
                }
                else
                {
                    try
                    {
                        //prepare info for log file
                        invoiceContent.Add(invoiceNumber + "_" + carN, " בקליטת חשבונית מספר  " + invoiceNumber + " ' לא נמצא נהג לרכב מספר " + carN);
                    }
                    catch (Exception) { }
                }
            }
            else
            {
                invoiceDetail["new_taarihtipul"] = taarihHishbonitDate;
                invoiceDetail["new_costcenter"] = "111111111";
            }

            invoiceDetail["uomid"] = new EntityReference("uom", new Guid(defaultUnitGuid));
            //find product by name & create lookup for product in invoice detail

            invoiceParams = new SortedDictionary<string, string>();
            invoiceParams.Add("name", productName);
            EntityCollection prod = Factory.BusinessEntityByAttribute(service, Product.EntityLogicalName, invoiceParams);
            if (prod.Entities.Count > 0)
            {
                Product entity = prod.Entities[0].ToEntity<Product>();

                invoiceDetail["productid"] = new EntityReference("product", entity.ProductId.Value);
            }

            else
            {
                //we need try for case of key duplication
                try
                {
                    //prepare info for log file
                    invoiceContent.Add(invoiceNumber + "_" + productName, " קליטת חשבונית מספר " + invoiceNumber + "' נכשלה מהסיבה הבאה: מוצר " + productName + " לא קיים");
                }
                catch (Exception) { }
                //scip forward
                return;
            }


            //price
            if (invoiceDetailData.PricePerUnit >= 0)
            {
                invoiceDetail["priceperunit"] = new Money(invoiceDetailData.PricePerUnit);


            }
            else
            {
                invoiceDetail["new_zikuy_mehir_leehida"] = new Money(invoiceDetailData.PricePerUnit);
                invoiceDetail["new_zikuy"] = true;
            }
            if (invoiceDetailData.Tax >= 0)
            {
                invoiceDetail["tax"] = new Money(invoiceDetailData.Tax);

            }
            else
            {
                invoiceDetail["new_zikuy_maam"] = new Money(invoiceDetailData.Tax);
                invoiceDetail["new_zikuy"] = true;
                //preparing data to update Invoice
                collectZikuyMaam += invoiceDetailData.Tax;
            }



            invoiceDetail["new_kamutsahhakol"] = invoiceDetailData.FuelAmount;

            invoiceDetail["quantity"] = 1.0M;

            if (invoiceDetailData.StationName != null)
            {
                invoiceDetail["new_shemtahana"] = invoiceDetailData.StationName;
                invoiceDetail["new_mispartahanaa"] = invoiceDetailData.StationNum;

                int sugDelekPKvalue = GetNew_SugDelekpicValue(invoiceDetailData.New_SugDelek);
                if (sugDelekPKvalue != 0)
                    invoiceDetail["new_sugdelekpic"] = new OptionSetValue(sugDelekPKvalue);


                invoiceDetail["new_klitatdalkan"] = true;
                invoiceDetail["new_sugpeula"] = invoiceDetailData.ActionType;

                #region update KM
                //update kilometrag in rehev
                if (invoiceDetailData.ActionType != 420 && invoiceDetailData.ActionType != 810)
                {
                    invoiceDetail["new_kilometers"] = invoiceDetailData.Kilometrag;

                    //update rehev                    
                    if (kilometrag < invoiceDetailData.Kilometrag)
                    {
                        try
                        {
                            invoiceParams = null;
                            invoiceParams = new SortedDictionary<string, string>();
                            invoiceParams.Add("carId", carId);
                            invoiceParams.Add("kilometrag", invoiceDetailData.Kilometrag.ToString());
                            Factory.UpdateEntity(service, "new_kartisrehev", invoiceParams);
                        }
                        catch
                        {
                            try
                            {
                                //prepare info for log file
                                invoiceContent.Add(invoiceNumber + "_" + carN, " בקליטת חשבונית מספר  " + invoiceNumber + " עידכון ק\"מ ברכב מספר " + carN + " נכשל");
                            }
                            catch (Exception) { }
                        }
                    }
                    //if hatima entity exist (if got it before)
                    if (hatimaEntity != null)
                    {
                        //only if the kilometers in hatima exist act
                        if (hatimaEntity.New_Kilometraj_behatima != null)
                        {
                            try
                            {
                                //get kilometerg usabilty = km of hasbonit - hatima km
                                decimal kilometrajUsabilty = invoiceDetailData.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
                                decimal sumKilometrage = -1;
                                //create new invoice daetails
                                SortedDictionary<string, string> kmInvoiceParams = null;
                                kmInvoiceParams = new SortedDictionary<string, string>();
                                kmInvoiceParams.Add("new_hatimaid", hatimaEntity.New_HatimaId.Value.ToString());

                                if (kilometrajUsabilty < 0)
                                {

                                    try
                                    {
                                        //prepare info for log file
                                        invoiceContent.Add(invoiceNumber + "_" + carN, " עידכון ק\"מ ברכב מספר " + carN + " בחתימה נכשל משום שהניצול הכללי קטן מאפס");
                                    }
                                    catch (Exception) { }

                                }
                                else
                                {
                                    //if old value exist
                                    if (hatimaEntity.New_totalkmuse != null)
                                    {
                                        //check new value is bigger then old one
                                        if (kilometrajUsabilty > hatimaEntity.New_totalkmuse.Value)
                                        {
                                            kmInvoiceParams.Add("new_totalkmuse", kilometrajUsabilty.ToString());
                                        }
                                    }// old value doesn't exist set new one
                                    else
                                    {
                                        kmInvoiceParams.Add("new_totalkmuse", kilometrajUsabilty.ToString());
                                    }
                                }

                                //get hatima date
                                DateTime hatimaFromDate = Convert.ToDateTime(hatimaEntity.New_MeTaarih.Value);
                                //check hasboint date isn't empty
                                if (hasbonitDate != DateTime.MinValue)
                                {
                                    //find year interval for hasbonit
                                    int yearInterval = 1;
                                    while (hatimaFromDate.AddYears(yearInterval) < hasbonitDate)
                                    {
                                        yearInterval++;
                                    }
                                    //if hasbonit year interval is relevent for current year calculat year km useblitly 
                                    if (hatimaFromDate.AddYears(yearInterval) > DateTime.Now && hatimaFromDate.AddYears(yearInterval - 1) <= DateTime.Now)
                                    {
                                        //if its the first year set year usebilty as total usebilty
                                        if (yearInterval == 1)
                                        {
                                            sumKilometrage = kilometrajUsabilty;
                                        }
                                        else
                                        {
                                            //otherwise find last knowen km
                                            InvoiceDetail inv = new InvoiceDetail();
                                            EntityCollection bec = Factory.GetAttributeBetweenDates(service, hatimaEntity.New_HatimaId.Value.ToString(), "new_hatima", InvoiceDetail.EntityLogicalName.ToString(), "new_taarihtipul", hatimaFromDate.AddYears(yearInterval));
                                            if (bec.Entities.Count > 0)
                                            {
                                                int index = -1;
                                                for (int i = bec.Entities.Count - 1; i > 0; i--)
                                                {
                                                    InvoiceDetail invSum = bec.Entities[i].ToEntity<InvoiceDetail>();
                                                    if (invSum.New_kilometers != null)
                                                    {
                                                        index = i;
                                                        break;
                                                    }
                                                }
                                                //if last known km exist calculat this year km usebility.
                                                if (index != -1)
                                                {
                                                    sumKilometrage = invoiceDetailData.Kilometrag - (bec.Entities[index].ToEntity<InvoiceDetail>()).New_kilometers.Value;
                                                }
                                                else //else start from hatima km.
                                                {
                                                    sumKilometrage = invoiceDetailData.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
                                                }
                                            }
                                            else
                                            {
                                                sumKilometrage = invoiceDetailData.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
                                            }
                                        }
                                        //if sumKilometrage is set update it to crm
                                        if (sumKilometrage != -1)
                                        {
                                            if (sumKilometrage > 0)
                                            {
                                                //set value if exist check that new value is bigger then old one
                                                if (hatimaEntity.New_yearkmuse != null)
                                                {
                                                    if (sumKilometrage > hatimaEntity.New_yearkmuse.Value)
                                                    {
                                                        kmInvoiceParams.Add("new_yearkmuse", sumKilometrage.ToString());
                                                    }
                                                }
                                                else
                                                {
                                                    kmInvoiceParams.Add("new_yearkmuse", sumKilometrage.ToString());
                                                }
                                            }
                                            else
                                            {
                                                try
                                                {
                                                    //prepare info for log file
                                                    invoiceContent.Add(invoiceNumber + "_" + carN, " עידכון ק\"מ ברכב מספר " + carN + " בחתימה נכשל משום שהניצול השנתי קטן מאפס");
                                                }
                                                catch (Exception) { }
                                            }
                                        }
                                    }
                                }
                                Factory.UpdateEntity(service, New_Hatima.EntityLogicalName.ToString(), kmInvoiceParams);
                            }
                            catch
                            {
                                try
                                {
                                    //prepare info for log file
                                    invoiceContent.Add(invoiceNumber + "_" + carN, " בקליטת חשבונית מספר  " + invoiceNumber + " עידכון ק\"מ ברכב מספר " + carN + " בחתימה נכשל");
                                }
                                catch (Exception) { }
                            }
                        }
                    }
                }
                #endregion
            }

            invoiceDetail["invoiceid"] = new EntityReference("invoice", invoiceId);
            //invoiceDetail.Description = kvpInvoiceDetails.Value.DescriptionInvDetails;


            try
            {
                Guid invoiceDetailGuid = service.Create(invoiceDetail);
            }
            catch (Exception ex)
            {
                try
                {
                    //prepare info for log file
                    invoiceContent.Add(invoiceNumber + "_" + carN, " טעינת מוצר חשבונית לרכב מספר " + carN + ", שגיאה: " + ex.Message);
                   // invoicesUnloaded++;
                }
                catch (Exception) { }
            }
        }



        public int GetNew_SugDelekpicValue(string name)
        {
            int new_SugDelekpic = 0;
            switch (name)
            {
                case "91":
                    new_SugDelekpic = 1;
                    break;
                case "96":
                    new_SugDelekpic = 2;
                    break;
                case "סולר":
                    new_SugDelekpic = 3;
                    break;
                case "95":
                    new_SugDelekpic = 4;
                    break;
                case "דלק מעורב":
                    new_SugDelekpic = 5;
                    break;
                case "98":
                    new_SugDelekpic = 6;
                    break;
                case "נטול 91":
                    new_SugDelekpic = 7;
                    break;
                case "דמי כרטיס":
                    new_SugDelekpic = 8;
                    break;
                case "50":
                    new_SugDelekpic = 9;
                    break;

            }

            return new_SugDelekpic;
        }

        public Guid CreateInvoice(Guid new_sapak, string invoiceName, SystemUser Owner, DateTime taarihHishbonitDate, CrmServiceClient service)
        {
            Guid invoiceId = Guid.Empty;
            int _Month = DateTime.Today.Month;
            int _Year = DateTime.Today.Year;
            int _Day = DateTime.Today.Day;
            string defaultPriceListGuid = Factory.DefaultHelper("pricelevel");
            string defaultCustomerGuid = Factory.DefaultHelper("account");
            string defaultCurrencyGuid = Factory.DefaultHelper("transactioncurrency");
            string defaultUnitGuid = Factory.DefaultHelper("uom");
            string defaultCostCenterGuid = Factory.DefaultHelper("new_costcenter");
            Invoice newInvoice = new Invoice();
            newInvoice.CustomerId = new EntityReference("account", new Guid(defaultCustomerGuid));
            newInvoice.PriceLevelId = new EntityReference("pricelevel", new Guid(defaultPriceListGuid));
            newInvoice.TransactionCurrencyId = new EntityReference("transactioncurrency", new Guid(defaultCurrencyGuid));
            newInvoice.new_sapak = new EntityReference("new_sapakim", new_sapak);
            newInvoice.New_taarihheshbonit = taarihHishbonitDate;
            newInvoice.Name = invoiceName;
            newInvoice.New_misparheshbonit = invoiceName;
            DateTime DayOfTheMonth = new DateTime(_Year, _Month, _Day);
            newInvoice.New_taarihklitatkovetz = DayOfTheMonth;
            newInvoice.New_makorheshbonit = new OptionSetValue(2);
            Money cm = new Money();
            cm.Value = 0;
            newInvoice.FreightAmount = cm;
            newInvoice.StatusCode = new OptionSetValue(200004);
            newInvoice.OwnerId = new EntityReference("systemuser", Owner.Id);
            invoiceId = service.Create(newInvoice);
            return invoiceId;
        }

        public InvoiceDetailsDataForDorAlon SetinvoiceDetailData(DataRow row, string additionalParam, DateTime taarihHishbonitDate, decimal maam)
        {
            string carNum = row["מס' רכב"].ToString();
           
            string new_sugdelek = row["סוג דלק"].ToString();
            string stationNum = row["מס' תחנה"].ToString();
            string buyDateStr = row["תאריך קנייה"].ToString().Trim().Split(null)[0];
            string buydateHour = row["שעת קנייה"].ToString().Split(null)[1];
            DateTime buyDate = DateTime.MinValue;
            string stationName = row["שם תחנה"].ToString();
            if (!string.IsNullOrWhiteSpace(buyDateStr))
            {
                buyDate = DateTime.Parse(buyDateStr + " " + buydateHour);
            }
            int actionType = Factory.ConvertStr_Int(row["סוג פעולה"].ToString());
            decimal pricePerUnit = Factory.ConvertStr_Dec(row[33].ToString());
            decimal fuelAmount = Factory.ConvertStr_Dec(row["סכום דלק"].ToString());
            decimal oilAmount = Factory.ConvertStr_Dec(row["סכום שמן"].ToString());
            decimal fuelPrice = Factory.ConvertStr_Dec(row["מחיר דלק"].ToString());
            decimal kilometrag = Factory.ConvertStr_Dec(row["מחיר דלק"].ToString());
            decimal fuelQuantity = Factory.ConvertStr_Dec(row["כמות דלק"].ToString());
            decimal totalamountlessfreight = Factory.ConvertStr_Dec(row[33].ToString());
            decimal extendedamount = totalamountlessfreight + ((maam * totalamountlessfreight) / 100);
            decimal tax = 0;
            if (stationNum != "61307")
                tax = (maam * totalamountlessfreight) / 100;
           
            return new InvoiceDetailsDataForDorAlon(carNum, new_sugdelek, taarihHishbonitDate, buyDate, stationNum, stationName,
             actionType, pricePerUnit, fuelAmount, oilAmount, fuelPrice, kilometrag, fuelQuantity, extendedamount,
             totalamountlessfreight, tax);
        }

        internal decimal MaamValueOfPeriod(CrmServiceClient service, DateTime date)
        {
            EntityCollection result = null;
            decimal maam = 0;

            try
            {

                ConditionExpression cond1 = new ConditionExpression();
                cond1.AttributeName = "new_start_date";
                cond1.Operator = ConditionOperator.OnOrBefore;
                //cond1.Values.Add(taarihHisbonit);
                cond1.Values.Add(date);


                ConditionExpression cond2 = new ConditionExpression();
                cond2.AttributeName = "new_end_date";
                cond2.Operator = ConditionOperator.Null;

                ConditionExpression[] conditionsOfLastPeriod = { cond1, cond2 };

                FilterExpression filter1 = new FilterExpression();
                filter1.FilterOperator = LogicalOperator.And;
                filter1.Conditions.AddRange(conditionsOfLastPeriod);


                ConditionExpression cond3 = new ConditionExpression();
                cond3.AttributeName = "new_start_date";
                cond3.Operator = ConditionOperator.OnOrBefore;
                //cond3.Values.Add(taarihHisbonit);
                cond3.Values.Add(date);


                ConditionExpression cond4 = new ConditionExpression();
                cond4.AttributeName = "new_end_date";
                cond4.Operator = ConditionOperator.OnOrAfter;
                //cond4.Values.Add(taarihHisbonit);
                cond4.Values.Add(date);

                ConditionExpression[] conditionsOfEndedPeriod = { cond3, cond4 };

                FilterExpression filter2 = new FilterExpression();
                filter2.FilterOperator = LogicalOperator.And;
                filter2.Conditions.AddRange(conditionsOfEndedPeriod);



                FilterExpression filter = new FilterExpression();
                filter.FilterOperator = LogicalOperator.Or;
                filter.Filters.AddRange(new FilterExpression[] { filter1, filter2 });
                //filter.Conditions = conditions;


                QueryExpression query = new QueryExpression();
                query.ColumnSet.AllColumns = true;
                query.EntityName = "new_maam";
                query.Criteria = filter;

                result = service.RetrieveMultiple(query);

                if (result.Entities.Count > 0)
                {

                    New_maam entity = result.Entities[0].ToEntity<New_maam>();
                    if (entity != null && entity.New_maam1 != null)
                    {
                        maam = entity.New_maam1.Value;
                    }
                    else maam = 0;

                }

            }
            catch (System.Web.Services.Protocols.SoapException s)
            {
                throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
            }

            return maam;
        }

        private string GetDriverOfX_period(CrmServiceClient service, string carId, string taarihTipul, out New_Hashala o_hasala, out New_Hatima o_hatima)
        {
            provider = new CultureInfo("he-IL");
            //removed because never been used - Yair
            //DateTime fromDate = new DateTime();
            //DateTime toDate = new DateTime();
            string driverGuid = string.Empty;
            o_hasala = null;
            o_hatima = null;

            SortedDictionary<string, string> invoiceParams = new SortedDictionary<string, string>();
            invoiceParams.Add("new_rehev1", carId);
            Entity hashala = Factory.SpecifyOFPeriod_OfAttr(service, "new_hashala", taarihTipul, invoiceParams, "new_metaarih", OrderType.Descending);

            if (hashala != null)
            {
                New_Hashala hashalaEntity = hashala.ToEntity<New_Hashala>();
                driverGuid = hashalaEntity.new_teudatzeut.Id.ToString();
                o_hasala = hashalaEntity;
                return driverGuid;
            }
            else
            {
                invoiceParams = null;
                invoiceParams = new SortedDictionary<string, string>();
                invoiceParams.Add("new_hatima", carId);
                Entity hatima = Factory.SpecifyOFPeriod_OfAttr(service, "new_hatima", taarihTipul, invoiceParams, "new_metaarih", OrderType.Descending);
                if (hatima != null)
                {
                    New_Hatima hatimaEntity = hatima.ToEntity<New_Hatima>();
                    driverGuid = hatimaEntity.new_teudatzehut.Id.ToString();
                    o_hatima = hatimaEntity;
                    return driverGuid;
                }

            }
            return driverGuid;
        }

    }
}