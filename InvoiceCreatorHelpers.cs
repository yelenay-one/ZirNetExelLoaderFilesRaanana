using CrmEarlyBound;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Import.ImportCommon
{
    public partial class InvoiceClass
    {

        #region Helpers

        void InvoiceCreater(CrmServiceClient service, New_Sapakim entity, string makor, int makorN, SortedDictionary<string, InvoiceData> dataTransporter)
        {
            provider = new CultureInfo("he-IL");
            invoicesLoaded = dataTransporter.Count;

            #region Create Invoice

            //set today's date 
            int _Month = DateTime.Today.Month;
            int _Year = DateTime.Today.Year;
            int _Day = DateTime.Today.Day;


            foreach (KeyValuePair<string, InvoiceData> kvpInvoice in dataTransporter)
            {
                //create invoice 
                Invoice newInvoice = new Invoice();
                newInvoice.CustomerId = new EntityReference("account", new Guid(defaultCustomerGuid));
                newInvoice.PriceLevelId = new EntityReference("pricelevel", new Guid(defaultPriceListGuid));
                newInvoice.TransactionCurrencyId = new EntityReference("transactioncurrency", new Guid(defaultCurrencyGuid));
                newInvoice.new_sapak = new EntityReference("new_sapakim", entity.New_SapakimId.Value);               
                newInvoice.Description = discription;
                //string invoiceName = kvpInvoice.Key;
                string invoiceName = kvpInvoice.Value.InvoiceName;
                newInvoice.Name = invoiceName;
                newInvoice.New_misparheshbonit = kvpInvoice.Key.ToString();

                try
                {
                    // invoiceDate = DateTime.Parse(kvpInvoice.Value.TaarihHisbonit, CultureInfo.GetCultureInfo("en-US").DateTimeFormat);

                    invoiceDate = DateTime.Parse(kvpInvoice.Value.TaarihHisbonit).ToLocalTime();//, provider);
                }
                catch (FormatException)
                {
                    invoiceDate = DateTime.Parse(kvpInvoice.Value.TaarihHisbonit).ToLocalTime();
                    //provider = new CultureInfo("es-ES");
                   // invoiceDate = DateTime.Parse(kvpInvoice.Value.TaarihHisbonit, CultureInfo.GetCultureInfo("en-US").DateTimeFormat).ToLocalTime();//, provider);
                }
                newInvoice.New_taarihheshbonit = invoiceDate;
                newInvoice.New_makorheshbonit = new OptionSetValue(makorN);
                DateTime DayOfTheMonth = new DateTime(_Year, _Month, _Day);
                newInvoice.New_taarihklitatkovetz = DayOfTheMonth;
                //newInvoice.new_taarihklitatkovetz.date = DateTime.Today.Date.ToString();



                Money cm = new Money();
                cm.Value = Factory.ConvertStr_Dec(kvpInvoice.Value.Freihtammount);
                newInvoice.FreightAmount = cm;

                newInvoice.StatusCode = new OptionSetValue(200004);
                newInvoice.OwnerId = new EntityReference("systemuser", currentUser.SystemUserId.Value);
                Guid invoiceGuid = service.Create(newInvoice);

                //create invoice details for current invoice 
                if (invoiceDate == DateTime.Today) invoiceDate = new DateTime(1900, 1, 1);
                //if(makorN == 2) //דלק
                InvoiceDetailsCreater(service, invoiceGuid, invoiceName, kvpInvoice.Value.Details, invoiceDate, makorN);

            }
            #endregion Create Invoice
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        /// <param name="invoiceGuid"></param>
        /// <param name="invoiceName"></param>
        /// <param name="invoiceDetailsParams"></param>
        /// <param name="invoiceDate"></param>
        /// <param name="makorN"></param>
        void InvoiceDetailsCreater(CrmServiceClient service, Guid invoiceGuid, string invoiceName, SortedDictionary<string, InvoiceDetailsData> invoiceDetailsParams, DateTime invoiceDate, int makorN = -1)
        {
            #region CreateInvoceDetails

            #region Declarations
            provider = new CultureInfo("he-IL");
            decimal collectZikuyMaam = 0;
            string carId = null;
          /*  DateTime fromDate;
            DateTime toDate;*/
            DateTime taarihTipul;
            SortedDictionary<string, string> invoiceParams = null;
            Account driverOfX_period = new Account();
            New_costcenter costcenterOfX_period = new New_costcenter();
            DateTime hasbonitDate = DateTime.MinValue;

            //keep current car's kilometrag
            decimal kilometrag = 0;

            #endregion Declarations

            foreach (KeyValuePair<string, InvoiceDetailsData> kvpInvoiceDetails in invoiceDetailsParams)
            {
                InvoiceDetail invoiceDetail = new InvoiceDetail();
                //used for updated in hasala and hatima
                New_Hashala hasalaEntity = null;
                New_Hatima hatimaEntity = null;

                //find car by carN & create lookup for car in invoice detail
                string carN = Factory.LicensePlateCorrector(kvpInvoiceDetails.Value.CarN);
                if (carN == "83620301")
                {
                    carN = "83620301";
                }
                //if it's äîöàú çùáåï îôåøè so we have no car =>  carN = 0
                if (carN != "0")
                {
                    invoiceParams = new SortedDictionary<string, string>();
                    invoiceParams.Add("new_name", carN);
                    EntityCollection car = Factory.BusinessEntityByAttribute(service, New_KartisRehev.EntityLogicalName, invoiceParams);
                    if (car != null && car.Entities.Count > 0)
                    {
                        New_KartisRehev entity = car.Entities[0].ToEntity<New_KartisRehev>();

                        invoiceDetail.new_rehev = new EntityReference("new_kartisrehev", entity.New_KartisRehevId.Value);
                       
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
                        continue;
                    }

                    //taarih Tipul
                    if (kvpInvoiceDetails.Value.TaarihTipul != null)
                    {
                        provider = new CultureInfo("he-IL");
                        Factory.WriteLogDebug(String.Format("kvpInvoiceDetails.Value.TaarihTipul: {0}", kvpInvoiceDetails.Value.TaarihTipul));
                        if (kvpInvoiceDetails.Value.IsShtifomat)
                        {
                            //try
                            //{
                            //    //provider = new CultureInfo("en-US");
                            //    //YY taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, provider);
                            //    taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, CultureInfo.GetCultureInfo("en-US").DateTimeFormat);

                            //}
                            //catch (Exception)
                            //{
                            //    //YY provider = System.Threading.Thread.CurrentThread.CurrentCulture;
                            //    taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, CultureInfo.GetCultureInfo("en-ER").DateTimeFormat);
                            //}
                            try
                            {
                                //provider = new CultureInfo("en-US");
                                taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, provider);
                            }
                            catch (Exception)
                            {
                                //provider = System.Threading.Thread.CurrentThread.CurrentCulture;
                                taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, provider);
                            }
                        }
                        else
                        {
                            
                            try
                            {
                                if (!String.IsNullOrEmpty(kvpInvoiceDetails.Value.TimeTipul))
                                {
                                   // taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul);
                                    
                                    string fullDatetime = String.Format("{0} {1}", kvpInvoiceDetails.Value.TaarihTipul, kvpInvoiceDetails.Value.TimeTipul);
                                    taarihTipul = DateTime.Parse(fullDatetime, provider);
                                    // taarihTipul = DateTime.Parse(fullDatetime, CultureInfo.GetCultureInfo("en-US").DateTimeFormat);
                                    Factory.WriteLogDebug(String.Format("kvpInvoiceDetails.Value.TaarihTipul: {0}", taarihTipul.ToString("s")));
                                }
                                else
                                {
                                    taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, provider);
                                   // taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, CultureInfo.GetCultureInfo("en-US").DateTimeFormat);
                                }
                            }
                            catch (FormatException)
                            {
                                //provider = new CultureInfo("es-ES");
                                // YY 
                                taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, provider);
                               // taarihTipul = DateTime.Parse(kvpInvoiceDetails.Value.TaarihTipul, CultureInfo.GetCultureInfo("en-ER").DateTimeFormat);

                            }
                        }

                        invoiceDetail.New_taarihtipul = taarihTipul.ToLocalTime();
                        Factory.WriteLogDebug(string.Format("invoiceDetail.new_taarihtipul {0}", invoiceDetail.New_taarihtipul.Value));
                        hasbonitDate = taarihTipul;
                        //find driver of X-Period and cost center
                        //string driverGuid = GetDriverOfX_period(service, carId, kvpInvoiceDetails.Value.TaarihTipul);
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
                                    invoiceDetail.new_naagbehashala = new EntityReference();
                                    invoiceDetail.new_naagbehashala.Id = driverOfX_period.AccountId.Value;
                                    //invoiceDetail.new_naagbehashala.name = driverOfX_period.name;
                                    //invoiceDetail.new_naagbehashala.type = EntityName.account.ToString();//"account";

                                    if (hatimaEntity != null)
                                    {
                                        invoiceDetail.new_hatima = new EntityReference();
                                        invoiceDetail.new_hatima.Id = hatimaEntity.New_HatimaId.Value;
                                    }
                                    else if (hasalaEntity != null)
                                    {
                                        invoiceDetail.new_hashhala = new EntityReference();
                                        invoiceDetail.new_hashhala.Id = hasalaEntity.New_HashalaId.Value;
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

                                    invoiceDetail.New_ShemHanaag = driverOfX_period.New_ShemPrati + " " + driverOfX_period.New_ShemMishpaha;

                                    //invoiceDetail.New_zakay = new CrmBoolean();
                                    if (driverOfX_period.New_Zakay != null)
                                        invoiceDetail.New_zakay = driverOfX_period.New_Zakay.Value;
                                    else
                                        invoiceDetail.New_zakay = false;
                                    //find cost center of x-period for current driver
                                    invoiceParams = null;
                                    invoiceParams = new SortedDictionary<string, string>();
                                    invoiceParams.Add("new_nahag", driverGuid);

                                    Entity cc = Factory.SpecifyOFPeriod_OfAttr(service, "new_costcenter", kvpInvoiceDetails.Value.TaarihTipul, invoiceParams, "new_metaarih", OrderType.Descending);
                                    if (cc != null)
                                    {
                                        costcenterOfX_period = cc.ToEntity<New_costcenter>();
                                        invoiceDetail.New_CostCenter = costcenterOfX_period.New_name;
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

                    //if taarihTipull is null => use taarihHishbonit as taarihTipul & don't find any driver
                    else
                    {
                        invoiceDetail.New_taarihtipul = invoiceDate;
                        invoiceDetail.New_CostCenter = "111111111";
                    }

                }//end check for carN = 0;

                //set default unit
                invoiceDetail.UoMId = new EntityReference("uom", new Guid(defaultUnitGuid));
                //find product by name & create lookup for product in invoice detail
                string productName = kvpInvoiceDetails.Value.ProductName;

                invoiceParams = new SortedDictionary<string, string>();
                invoiceParams.Add("name", productName);
                EntityCollection prod = Factory.BusinessEntityByAttribute(service, Product.EntityLogicalName, invoiceParams);
                if (prod.Entities.Count > 0)
                {
                    Product entity = prod.Entities[0].ToEntity< Product>();

                    invoiceDetail.ProductId = new EntityReference();
                    invoiceDetail.ProductId.Id = entity.ProductId.Value;
                    invoiceDetail.ProductId.LogicalName = "product";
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
                    continue;
                }

                //tax & price compensation proccessing

                //price
                if (kvpInvoiceDetails.Value.PricePerUnit >= 0)
                {
                    invoiceDetail.PricePerUnit = new Money();
                    invoiceDetail.PricePerUnit.Value = kvpInvoiceDetails.Value.PricePerUnit;

                }
                else
                {
                    invoiceDetail.New_Zikuy_mehir_leehida = new Money();
                    invoiceDetail.New_Zikuy_mehir_leehida.Value = kvpInvoiceDetails.Value.PricePerUnit;

                    //set check box for compensation(zikuy)
                    invoiceDetail.New_Zikuy = true;

                }

                //tax
                if (kvpInvoiceDetails.Value.Tax >= 0)
                {
                    invoiceDetail.Tax = new Money();
                    invoiceDetail.Tax.Value = kvpInvoiceDetails.Value.Tax;


                }
                else
                {
                    invoiceDetail.New_zikuy_maam = new Money();
                    invoiceDetail.New_zikuy_maam.Value = kvpInvoiceDetails.Value.Tax;

                    //set check box for compensation(zikuy)
                    invoiceDetail.New_Zikuy = true;

                    //preparing data to update Invoice
                    collectZikuyMaam += kvpInvoiceDetails.Value.Tax;
                }
                //END of tax & price compensation proccessing 

                invoiceDetail.New_kamutsahhakol = kvpInvoiceDetails.Value.KamutSaahakol;

                invoiceDetail.Quantity = 1;

                //delek & sonol invoice details special part
                if (kvpInvoiceDetails.Value.ShemTahana != null)
                {
                    invoiceDetail.New_shemtahana = kvpInvoiceDetails.Value.ShemTahana;
                    invoiceDetail.New_mispartahanaa = kvpInvoiceDetails.Value.MesparTahana;

                    invoiceDetail.New_sugdelekpic = new OptionSetValue();
                    invoiceDetail.New_sugdelekpic.Value = kvpInvoiceDetails.Value.SugDelekPKvalue;

                    invoiceDetail.New_klitatdalkan = true;
                    invoiceDetail.New_sugpeula = kvpInvoiceDetails.Value.SugPaula;

                    #region update KM
                    //update kilometrag in rehev
                    if (kvpInvoiceDetails.Value.SugPaula != 420 && kvpInvoiceDetails.Value.SugPaula != 810){
                        invoiceDetail.New_kilometers = kvpInvoiceDetails.Value.Kilometrag;

                        //update rehev                    
                        if (kilometrag < kvpInvoiceDetails.Value.Kilometrag)
                        {
                            try
                            {
                                invoiceParams = null;
                                invoiceParams = new SortedDictionary<string, string>();
                                invoiceParams.Add("carId", carId);
                                invoiceParams.Add("kilometrag", kvpInvoiceDetails.Value.Kilometrag.ToString());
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
                                    decimal kilometrajUsabilty = kvpInvoiceDetails.Value.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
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
                                                        InvoiceDetail invSum = bec.Entities[i].ToEntity< InvoiceDetail>();
                                                        if (invSum.New_kilometers != null)
                                                        {
                                                            index = i;
                                                            break;
                                                        }
                                                    }
                                                    //if last known km exist calculat this year km usebility.
                                                    if (index != -1)
                                                    {
                                                        sumKilometrage = kvpInvoiceDetails.Value.Kilometrag - (bec.Entities[index].ToEntity< InvoiceDetail>()).New_kilometers.Value;
                                                    }
                                                    else //else start from hatima km.
                                                    {
                                                        sumKilometrage = kvpInvoiceDetails.Value.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
                                                    }
                                                }
                                                else
                                                {
                                                    sumKilometrage = kvpInvoiceDetails.Value.Kilometrag - hatimaEntity.New_Kilometraj_behatima.Value;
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


                invoiceDetail.InvoiceId = new EntityReference();
                invoiceDetail.InvoiceId.Id = invoiceGuid;
                invoiceDetail.InvoiceId.LogicalName = "invoice";


                if (kvpInvoiceDetails.Value.IsPaz)
                {
                    invoiceDetail.New_shumdelek = new Money();
                    invoiceDetail.New_shumdelek.Value = kvpInvoiceDetails.Value.Shumdelek;

                    invoiceDetail.New_camutdelek = kvpInvoiceDetails.Value.Camutdelek;

                    invoiceDetail.New_schumshemen = new Money();
                    invoiceDetail.New_schumshemen.Value = kvpInvoiceDetails.Value.Schumshemen;

                    invoiceDetail.New_shumsherutim = new Money();
                    invoiceDetail.New_shumsherutim.Value = kvpInvoiceDetails.Value.Shumsherutim;

                    invoiceDetail.New_shumshonot = new Money();
                    invoiceDetail.New_shumshonot.Value = kvpInvoiceDetails.Value.Shumshonot;

                    invoiceDetail.New_shumnosaf = new Money();
                    invoiceDetail.New_shumnosaf.Value = kvpInvoiceDetails.Value.Shumnosaf;

                    invoiceDetail.New_maamdelek = new Money();
                    invoiceDetail.New_maamdelek.Value = kvpInvoiceDetails.Value.Maamdelek;
                    invoiceDetail.New_maamshemen = new Money();
                    invoiceDetail.New_maamshemen.Value = kvpInvoiceDetails.Value.Maamshemen;
                    invoiceDetail.New_maamsherutim = new Money();
                    invoiceDetail.New_maamsherutim.Value = kvpInvoiceDetails.Value.Maamsherutim;
                    invoiceDetail.New_maamshonot = new Money();
                    invoiceDetail.New_maamshonot.Value = kvpInvoiceDetails.Value.Maamshonot;
                    invoiceDetail.New_maamnosaf = new Money();
                    invoiceDetail.New_maamnosaf.Value = kvpInvoiceDetails.Value.Maamnosaf;
                }
                //take care about elbar  && new-kopol 5 special products
                if (kvpInvoiceDetails.Value.SpecialProducts != null && kvpInvoiceDetails.Value.IsAvis == false)
                {

                    invoiceDetail.New_maam_schirut = new Money();
                    invoiceDetail.New_maam_schirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_maam_schirut"];
                    invoiceDetail.Tax = new Money();
                    invoiceDetail.Tax.Value = kvpInvoiceDetails.Value.SpecialProducts["tax"];
                    
                    //--> invoiceDetail.Attributes.Add("totaltax",new Money(kvpInvoiceDetails.Value.SpecialProducts["totaltax"]));

                    invoiceDetail.New_lelo_maam = new Money();
                    invoiceDetail.New_lelo_maam.Value = kvpInvoiceDetails.Value.SpecialProducts["new_lelo_maam"];

                    invoiceDetail.New_maam_achzaka = new Money();
                    invoiceDetail.New_maam_achzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_maam_achzaka"];

                    invoiceDetail.New_achzaka = new Money();
                    invoiceDetail.New_achzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_achzaka"];

                    invoiceDetail.New_schirut = new Money();
                    invoiceDetail.New_schirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_schirut"];

                    invoiceDetail.New_agratrishui_all = new Money();
                    if (kvpInvoiceDetails.Value.SpecialProducts.ContainsKey("new_agratrishui_all"))
                        invoiceDetail.New_agratrishui_all.Value = kvpInvoiceDetails.Value.SpecialProducts["new_agratrishui_all"];
                    else
                        invoiceDetail.New_agratrishui_all.Value = 0;

                    invoiceDetail.New_insurence_all = new Money();
                    if (kvpInvoiceDetails.Value.SpecialProducts.ContainsKey("new_insurence_all"))
                        invoiceDetail.New_insurence_all.Value = kvpInvoiceDetails.Value.SpecialProducts["new_insurence_all"];
                    else
                        invoiceDetail.New_insurence_all.Value = 0;


                    invoiceDetail.new_hishtatfut_azmit = new Money();
                    if (kvpInvoiceDetails.Value.SpecialProducts.ContainsKey("new_hishtatfut_azmit"))
                        invoiceDetail.new_hishtatfut_azmit.Value = kvpInvoiceDetails.Value.SpecialProducts["new_hishtatfut_azmit"];
                    else
                        invoiceDetail.new_hishtatfut_azmit.Value = 0;

                    invoiceDetail.new_maam_hishtatfut_azmit = new Money();
                    if (kvpInvoiceDetails.Value.SpecialProducts.ContainsKey("new_maam_hishtatfut_azmit"))
                        invoiceDetail.new_maam_hishtatfut_azmit.Value = kvpInvoiceDetails.Value.SpecialProducts["new_maam_hishtatfut_azmit"];
                    else
                        invoiceDetail.new_maam_hishtatfut_azmit.Value = 0;


                }

                //take care about Avis special products
                if (kvpInvoiceDetails.Value.SpecialProducts != null && kvpInvoiceDetails.Value.IsAvis == true)
                {

                    invoiceDetail.New_Avisschirut = new Money();
                    invoiceDetail.New_Avisschirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_avisschirut"];

                    invoiceDetail.New_hefreshschirut = new Money();
                    invoiceDetail.New_hefreshschirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_hefreshschirut"];

                    invoiceDetail.New_AVISachzaka = new Money();
                    invoiceDetail.New_AVISachzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_avisachzaka"];

                    invoiceDetail.New_hefreshachzaka = new Money();
                    invoiceDetail.New_hefreshachzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_hefreshachzaka"];

                    invoiceDetail.New_Insurence = new Money();
                    invoiceDetail.New_Insurence.Value = kvpInvoiceDetails.Value.SpecialProducts["new_insurence"];

                    invoiceDetail.New_agratrishui = new Money();
                    invoiceDetail.New_agratrishui.Value = kvpInvoiceDetails.Value.SpecialProducts["new_agratrishui"];

                    invoiceDetail.New_ribit = new Money();
                    invoiceDetail.New_ribit.Value = kvpInvoiceDetails.Value.SpecialProducts["new_ribit"];

                    invoiceDetail.New_AVISmaamschirut = new Money();
                    invoiceDetail.New_AVISmaamschirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_avismaamschirut"];

                    invoiceDetail.New_Avismaamhefreshschirut = new Money();
                    invoiceDetail.New_Avismaamhefreshschirut.Value = kvpInvoiceDetails.Value.SpecialProducts["new_avismaamhefreshschirut"];

                    invoiceDetail.New_Avismaamachzaka = new Money();
                    invoiceDetail.New_Avismaamachzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_avismaamachzaka"];

                    invoiceDetail.New_maamhefreshachzaka = new Money();
                    invoiceDetail.New_maamhefreshachzaka.Value = kvpInvoiceDetails.Value.SpecialProducts["new_maamhefreshachzaka"];

                    invoiceDetail.New_maamribit = new Money();
                    invoiceDetail.New_maamribit.Value = kvpInvoiceDetails.Value.SpecialProducts["new_maamribit"];




                    if (kvpInvoiceDetails.Value.PricePerUnit >= 0)
                    {
                        invoiceDetail.Tax = new Money();
                        invoiceDetail.Tax.Value = kvpInvoiceDetails.Value.Tax;

                        invoiceDetail.PricePerUnit = new Money();
                        invoiceDetail.PricePerUnit.Value = kvpInvoiceDetails.Value.PricePerUnit;

                        //set check box for compensation(zikuy)
                        invoiceDetail.New_Zikuy = false;

                    }
                    else
                    {
                        invoiceDetail.New_zikuy_maam = new Money();
                        invoiceDetail.New_zikuy_maam.Value = kvpInvoiceDetails.Value.Tax;

                        //set check box for compensation(zikuy)
                        invoiceDetail.New_Zikuy = true;

                        invoiceDetail.New_Zikuy_mehir_leehida = new Money();
                        invoiceDetail.New_Zikuy_mehir_leehida.Value = kvpInvoiceDetails.Value.PricePerUnit;
                    }
                }

                invoiceDetail.Description = kvpInvoiceDetails.Value.DescriptionInvDetails;

                try
                {
                    Guid invoiceDetailGuid = service.Create(invoiceDetail);
                }
                catch(Exception ex)
                {
                    try
                    {
                        //prepare info for log file
                        invoiceContent.Add(invoiceNumber + "_" + carN, " טעינת מוצר חשבונית לרכב מספר " + carN + ", שגיאה: " + ex.Message);
                        invoicesUnloaded++;
                    }
                    catch (Exception) { }
                }

            }

            //update invoice for zikuiMaam
            if (collectZikuyMaam < 0)
            {

            }

            #endregion CreateInvoceDetails
        }

        /// <summary>
        /// Checks if car numbet exist in crm
        /// </summary>
        /// <param name="service">crm service</param>
        /// <param name="carN">car number</param>
        /// <returns>true if exist false otherwise</returns>
        private bool CheckIsCarExistInCRM(CrmServiceClient service, string carN)
        {
            try
            {
                SortedDictionary<string, string> invoiceParams = new SortedDictionary<string, string>();
                carN = Factory.LicensePlateCorrector(carN);
                if(invoiceContent.ContainsKey(invoiceNumber + "_" + carN))
                {
                    return false;
                }
                invoiceParams.Add("new_name", carN);
                EntityCollection car = Factory.BusinessEntityByAttributeForCarTest(service, New_KartisRehev.EntityLogicalName, invoiceParams);
                if (car != null && car.Entities.Count > 0)
                {
                    return true;
                }
                else
                {
                    if (carN[0] == '0')
                    {
                        carN = carN.Substring(1);
                        car = Factory.BusinessEntityByAttributeForCarTest(service, New_KartisRehev.EntityLogicalName, invoiceParams);
                        if (car != null && car.Entities.Count > 0)
                        {
                            return true;
                        }
                        else
                        {
                            //prepare info for log file
                            addErrorToInvoiceContent(invoiceNumber + "_" + carN, " קליטת חשבונית מספר  " + invoiceNumber + " ' נכשלה מהסיבה הבאה: רכב " + carN + "  לא קיים");
                            return false;
                        }
                    }
                    else
                    {
                        //prepare info for log file
                        addErrorToInvoiceContent(invoiceNumber + "_" + carN, " קליטת חשבונית מספר  " + invoiceNumber + " ' נכשלה מהסיבה הבאה: רכב " + carN + "  לא קיים");
                        return false;
                    }

                
                }
            }
            catch(Exception)
            {
               //prepare info for log file
               addErrorToInvoiceContent(invoiceNumber + "_" + carN, " קליטת חשבונית מספר  " + invoiceNumber + " ' נכשלה מהסיבה הבאה: ישנה בעיה בנתוני רכב מספר " + carN);
               return false;
            }
        }

        #endregion Helpers

        private void addErrorToInvoiceContent(string header, string message)
        {
            try
            {
                if (invoiceContent == null)
                {
                    invoiceContent = new SortedDictionary<string,string>();
                }
                invoiceContent.Add(header, message);
            }
            catch
            {
            }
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
                New_Hashala hashalaEntity = hashala.ToEntity< New_Hashala>();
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
                    New_Hatima hatimaEntity = hatima.ToEntity< New_Hatima>();
                    driverGuid = hatimaEntity.new_teudatzehut.Id.ToString();
                    o_hatima = hatimaEntity;
                    return driverGuid;
                }

            }
            return driverGuid;
        }

    }
}