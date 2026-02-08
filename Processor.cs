using CrmConnector;
using CrmEarlyBound;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

public static class Factory
{
    #region Getservice
    internal static CrmServiceClient GetCrmService(string connectionString=null)
    {
        CrmBase crmBase = null;
        if (connectionString == null)
            crmBase = new CrmBase();
        else
            crmBase = new CrmBase(connectionString);
        //crmBase.XrmService.CallerId = new Guid("CBB70D3A-20AB-E111-8AAA-00155D0E9404");
        return crmBase.XrmService;
    }

    internal static CrmServiceClient GetMetadataService()
    {
        CrmBase crmBase = new CrmBase();
        //crmBase.XrmService.CallerId = new Guid("CBB70D3A-20AB-E111-8AAA-00155D0E9404");
        return crmBase.XrmService;
    }

    #endregion Getservice


    #region CreateUpdate

    internal static void UpdateEntity(CrmServiceClient service, string entityName, SortedDictionary<string, string> dProp)
    {

        switch (entityName)
        {
            case "invoice":
                {
                    Invoice inv = new Invoice();
                    inv.New_maam = Factory.ConvertStr_Dec(dProp["new_maam"]);
                    inv.InvoiceId = new Guid(dProp["invoiceid"]);
                    service.Update(inv);
                }
                break;

            case "new_kartisrehev":
                {
                    New_KartisRehev car = new New_KartisRehev();
                    car.New_kilometers = Factory.ConvertStr_Dec(dProp["kilometrag"]);
                    car.New_KartisRehevId = new Guid(dProp["carId"]);
                    service.Update(car);
                }
                break;
            case "new_hatima":
                {
                    New_Hatima hatima = new New_Hatima();
                    if ((dProp.ContainsKey("new_totalkmuse")) && (!string.IsNullOrEmpty(dProp["new_totalkmuse"])))
                        hatima.New_totalkmuse = Factory.ConvertStr_Dec(dProp["new_totalkmuse"]);
                    if ((dProp.ContainsKey("new_yearkmuse")) && (!String.IsNullOrEmpty(dProp["new_yearkmuse"])))
                        hatima.New_yearkmuse = Factory.ConvertStr_Dec(dProp["new_yearkmuse"]);

                    hatima.New_HatimaId = new Guid(dProp["new_hatimaid"]);
                    service.Update(hatima);
                }
                break;
        }

    }

    #endregion CreateUpdate


    #region Queries

    //suitable for Htima, Hahsla, CostCenter entities
    internal static Entity SpecifyOFPeriod_OfAttrOld(CrmServiceClient service, string entityType, string taarihTipul, SortedDictionary<string, string> attr_value)
    {
        Entity result = null;
        EntityCollection coll = null;
        int i = 0;

        try
        {
            //from < x < to
            ConditionExpression cond1 = new ConditionExpression("new_metaarih", ConditionOperator.OnOrAfter, taarihTipul);
            ConditionExpression cond2 = new ConditionExpression("new_adtaarih", ConditionOperator.OnOrBefore, taarihTipul);
            ConditionExpression[] conditionsOfTime = { cond1, cond2 };
            FilterExpression filterOfTimeCond = new FilterExpression(LogicalOperator.And);
            filterOfTimeCond.Conditions.AddRange(conditionsOfTime);

            //from < x < null(no date value)
            ConditionExpression cond3 = new ConditionExpression("new_metaarih", ConditionOperator.OnOrAfter, taarihTipul);
            ConditionExpression cond4 = new ConditionExpression("new_adtaarih", ConditionOperator.Null);
            ConditionExpression[] conditionsOfOpenTime = { cond3, cond4 };

            FilterExpression filterOfOpenTimeCond = new FilterExpression(LogicalOperator.And);
            filterOfOpenTimeCond.Conditions.AddRange(conditionsOfOpenTime);

            //WHOLE filter of to dates conditions
            FilterExpression WholeTimeFilter = new FilterExpression();
            WholeTimeFilter.FilterOperator = LogicalOperator.Or;
            WholeTimeFilter.Filters.AddRange(new FilterExpression[] { filterOfOpenTimeCond, filterOfTimeCond });

            //guid or other strong attribute will give us correct entity
            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];

            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key.ToString();
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value.ToString());
                i++;
            }

            FilterExpression filterOfDynamicAttr = new FilterExpression(LogicalOperator.And);
            filterOfDynamicAttr.Conditions.AddRange(conditions);

            //FINAL filter
            FilterExpression filter = new FilterExpression(LogicalOperator.And);
            filter.Filters.AddRange(new FilterExpression[] { WholeTimeFilter, filterOfDynamicAttr });

            QueryExpression query = new QueryExpression(entityType);
            query.ColumnSet.AllColumns = true;
            query.Criteria = filter;

            coll = service.RetrieveMultiple(query);

            if (coll.Entities.Count > 0)
            {
                return coll.Entities[0];
            }
        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }

        return result;
    }

    internal static Entity SpecifyOFPeriod_OfAttr(CrmServiceClient service, string entityType, string _taarihTipul, SortedDictionary<string, string> attr_value)
    {
        return SpecifyOFPeriod_OfAttr(service, entityType, _taarihTipul, attr_value, String.Empty, OrderType.Descending);
    }
    internal static Entity SpecifyOFPeriod_OfAttr(CrmServiceClient service, string entityType, string _taarihTipul, SortedDictionary<string, string> attr_value, string orderBy, OrderType ordType)
    {
         //CultureInfo provider = Thread.CurrentThread.CurrentCulture;
        CultureInfo provider = new CultureInfo("he-IL");
        Entity result = null;
        EntityCollection coll = null;
        int i = 0;

        try
        {
            //guid or other strong attribute will give us correct entity
            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];

            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key.ToString();
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value.ToString());
                i++;

            }

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);

            QueryExpression query = new QueryExpression(entityType);
            query.ColumnSet.AllColumns = true;
            query.Criteria = filter;
            OrderExpression orderByExp = new OrderExpression();
            orderByExp.AttributeName = orderBy;
            orderByExp.OrderType = ordType;
            query.Orders.AddRange(new OrderExpression[] { orderByExp });
            coll = service.RetrieveMultiple(query);

            if (coll.Entities.Count > 0)
            {
                DateTime fromDate = new DateTime();
                DateTime toDate = new DateTime();
                DateTime taarihTipul = new DateTime();

                foreach (Entity be in coll.Entities)
                {
                    switch (entityType)
                    {
                        case "new_hashala":
                            {
                                #region new_hashala
                                New_Hashala entity = be.ToEntity<New_Hashala>();

                                if (entity != null)
                                {
                                    try
                                    {
                                        fromDate = entity.New_Metaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_Metaarih.ToString(), provider).ToUniversalTime();
                                    }
                                    catch
                                    {
                                        fromDate = new DateTime(1900, 2, 2);
                                    }

                                    try
                                    {
                                        toDate = entity.New_Adtaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_Adtaarih.ToString(), provider).ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        toDate = new DateTime(2999, 1, 1);
                                    }

                                    try
                                    {
                                        taarihTipul = DateTime.Parse(_taarihTipul);//.ToLocalTime().AddHours(3);//.ToUniversalTime();//,provider)
                                    }
                                    catch
                                    {
                                        taarihTipul = new DateTime(2999, 1, 1);//.ToUniversalTime();
                                    }



                                    if (fromDate.Date <= taarihTipul.Date && taarihTipul.Date < toDate.Date)
                                    {
                                        return be;
                                    }
                                }
                                #endregion new_hashala

                            } break;

                        case "new_hatima":
                            {
                                #region new_hatima
                                New_Hatima entity = be.ToEntity<New_Hatima>(); ;

                                if (entity != null)
                                {
                                    try
                                    {
                                        fromDate = entity.New_MeTaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_MeTaarih.ToString(), provider).ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        fromDate = new DateTime(1900, 2, 2);
                                    }

                                    try
                                    {
                                        toDate = entity.New_AdTaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_AdTaarih.ToString(), provider).ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        toDate = new DateTime(2999, 1, 1);
                                    }

                                    try
                                    {
                                        taarihTipul = DateTime.Parse(_taarihTipul);//.ToLocalTime().AddHours(3);//.ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        taarihTipul = new DateTime(2999, 1, 1);//.ToUniversalTime();
                                    }
                                    Factory.WriteLogDebug(string.Format("from: {0}, to: {1}, tipul: {2}, original: {3}",fromDate.Date, toDate.Date, taarihTipul.Date, _taarihTipul));
                                    //if (fromDate.Date <= taarihTipul && taarihTipul <= toDate)
                                    //shtofimat fix 18/01/2011
                                    if (taarihTipul.Hour == 0 && taarihTipul.Minute == 0)
                                    {
                                        if (coll.Entities.Count == 1)
                                        {
                                            if (fromDate.Date <= taarihTipul.Date && taarihTipul.Date <= toDate.Date)
                                            {
                                                return be;
                                            }
                                        }
                                        if (fromDate.Date <= taarihTipul.Date && taarihTipul.Date < toDate.Date)
                                        {
                                            return be;
                                        }
                                    }
                                    else
                                    {
                                        if (fromDate.Date <= taarihTipul.Date && taarihTipul.Date < toDate.Date)
                                        {
                                            return be;
                                        }
                                    }
                                }
                                #endregion new_hatima

                            } break;

                        case "new_costcenter":
                            {
                                #region new_costcenter
                                New_costcenter entity = be.ToEntity<New_costcenter>();

                                if (entity != null)
                                {
                                    try
                                    {
                                        fromDate = entity.New_metaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_metaarih.ToString(), provider).ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        fromDate = new DateTime(1900, 2, 2);
                                    }

                                    try
                                    {
                                        toDate = entity.New_adtaarih.Value.ToLocalTime();// DateTime.Parse(entity.New_adtaarih.ToString(), provider).ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        toDate = new DateTime(2999, 1, 1);
                                    }

                                    try
                                    {
                                        taarihTipul = DateTime.Parse(_taarihTipul);//.ToLocalTime().AddHours(3);//.ToUniversalTime();//,provider);
                                    }
                                    catch
                                    {
                                        taarihTipul = new DateTime(2999, 1, 1);//.ToUniversalTime();
                                    }



                                    if (fromDate.Date <= taarihTipul.Date && taarihTipul.Date < toDate.Date)
                                    {
                                        return be;
                                    }
                                }
                                #endregion new_costcenter

                            } break;
                    }
                }
            }

        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }

        return result;
    }

    internal static bool IfEntityExists(CrmServiceClient service, string invoiceNumber, string entityName, string attrName)
    {
        bool answer = false;

        EntityCollection result = null;

        try
        {
            ConditionExpression cond = new ConditionExpression();
            cond.AttributeName = attrName;
            cond.Operator = ConditionOperator.Equal;
            cond.Values.Add(invoiceNumber);
            ConditionExpression[] conditions = { cond };

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);
            
            QueryExpression query = new QueryExpression();
            query.ColumnSet.AllColumns = true;
            query.EntityName = entityName;
            query.Criteria = filter;


            result = service.RetrieveMultiple(query);

            if (result.Entities.Count > 0)
            {
                answer = true;
            }

        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }


        return answer;
    }

    internal static EntityCollection BusinessEntityByAttributeForCarTest(CrmServiceClient service, string entityName, SortedDictionary<string, string> attr_value)
    {

        EntityCollection result = null;
        int i = 0;
        // string cond = null;

        try
        {
            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];

            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key.ToString();
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value.ToString());
                i++;

            }

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);


            QueryExpression query = new QueryExpression();
            query.ColumnSet = new ColumnSet();
            ColumnSet settemp = new ColumnSet();
            settemp.AddColumns(new String[] { entityName.ToString() + "id" });

            query.EntityName = entityName.ToString();
            query.Criteria = filter;

            result = service.RetrieveMultiple(query);

            return result;
        }
        catch (System.Web.Services.Protocols.SoapException)
        {
            return result;
        }

        catch (System.Net.Sockets.SocketException)
        {
            return result;
        }
        catch (Exception)
        {
            return result;
        }
    }

    internal static EntityCollection BusinessEntityByAttribute(CrmServiceClient service, string entityName, SortedDictionary<string, string> attr_value, string cols = null)
    {
        EntityCollection result = null;
        int i = 0;

        try
        {
            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];
            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key.ToString();
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value.ToString());
                i++;
            }


            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);


            QueryExpression query = new QueryExpression();
            if (!string.IsNullOrWhiteSpace(cols))
                query.ColumnSet.AddColumns(cols.Split(','));
            else
                query.ColumnSet.AllColumns = true;
            query.EntityName = entityName.ToString();
            query.Criteria = filter;

            result = service.RetrieveMultiple(query);


            return result;

        }
        catch (System.Web.Services.Protocols.SoapException)
        {
            return result;
        }

        /* catching:
         * System.Net.Sockets.SocketException: Only one usage of each socket address 
         * (protocol/network address/port) is normally permitted
        */
        catch (System.Net.Sockets.SocketException)
        {
            return result;
        }
        catch (Exception ex)
        {
            return result;
        }
    }

    internal static EntityCollection BusinessEntityByAttribute(CrmServiceClient service, string entityName, SortedDictionary<string, string> attr_value, string orderByAtrr, OrderType i_OrderType)
    {

        EntityCollection result = null;
        int i = 0;
        // string cond = null;

        try
        {

            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];

            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                //KeyValuePair<string,string>  key = TakeByIndex(0, attr_value);



                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key.ToString();
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value.ToString());
                i++;

            }

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);

            OrderExpression ord = new OrderExpression();
            ord.AttributeName = orderByAtrr;
            ord.OrderType = i_OrderType;

            QueryExpression query = new QueryExpression();
            query.ColumnSet.AllColumns = true;
            query.Orders.Add(ord);

            query.EntityName = entityName.ToString();
            query.Criteria = filter;

            result = service.RetrieveMultiple(query);


            return result;

        }
        catch (System.Web.Services.Protocols.SoapException)
        {
            return result;
        }

        /* catching:
         * System.Net.Sockets.SocketException: Only one usage of each socket address 
         * (protocol/network address/port) is normally permitted
        */
        catch (System.Net.Sockets.SocketException)
        {
            return result;
        }
        catch (Exception)
        {
            return result;
        }
    }

    internal static EntityCollection GetAttributeBetweenDates(CrmServiceClient service, string attrValue, string attrName, string entityName, string dateAtrr, DateTime tillDate)
    {
        EntityCollection result = null;
        try
        {
            ConditionExpression cond = new ConditionExpression();
            cond.AttributeName = attrName;
            cond.Operator = ConditionOperator.Equal;
            cond.Values.Add(attrValue);

            ConditionExpression condDates = new ConditionExpression();
            condDates.AttributeName = dateAtrr;
            condDates.Operator = ConditionOperator.OnOrBefore;
            condDates.Values.Add(tillDate);

            ConditionExpression condnsugpeula = new ConditionExpression();
            condnsugpeula.AttributeName = "new_sugpeula";
            condnsugpeula.Operator = ConditionOperator.NotEqual;
            condnsugpeula.Values.Add("420");

            ConditionExpression[] conditions = { cond, condDates };

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);

            //ColumnSet columns = new ColumnSet();

            QueryExpression query = new QueryExpression();
            query.ColumnSet.AllColumns = true;
            query.EntityName = entityName;
            query.Criteria = filter;

            result = service.RetrieveMultiple(query);
            return result;
        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }
    }

    internal static EntityCollection GetAll(CrmServiceClient service, string attrName, string entityName)
    {
        EntityCollection result = null;

        try
        {
            ConditionExpression cond = new ConditionExpression();
            cond.AttributeName = attrName;
            cond.Operator = ConditionOperator.NotNull;

            ConditionExpression[] conditions = { cond };

            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);

            QueryExpression query = new QueryExpression();
            query.ColumnSet.AllColumns = true;
            query.EntityName = entityName;
            query.Criteria = filter;
            if (entityName.ToLower() == "systemuser")
            {
                query.Criteria.AddCondition(new ConditionExpression("new_approve_load_file", ConditionOperator.Equal, true));
                query.AddOrder("fullname", OrderType.Ascending);
            }

            result = service.RetrieveMultiple(query);

            return result;
        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }
    }

    internal static EntityCollection GetAllParkingNoTax(CrmServiceClient service, string attrName, string entityName)
    {
        EntityCollection result = null;

        try
        {
            QueryExpression query = new QueryExpression();
            query.ColumnSet.AddColumn("new_name");
            query.EntityName = entityName;
            //query.Criteria.Conditions.Add(new ConditionExpression("new_supplier", ConditionOperator.Equal, supplierGuid));
            //query.Criteria.Conditions.Add(new ConditionExpression("new_product", ConditionOperator.Equal, productGuid));
            result = service.RetrieveMultiple(query);

            return result;
        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("GetAllParkingNoTax!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }
    }

    internal static EntityCollection GetAllStationNoTax(CrmServiceClient service, string attrName, Guid supplierId, Guid productId)
    {
        EntityCollection result = null;

        try
        {
            QueryExpression query = new QueryExpression("new_stations_free_tax");
            query.ColumnSet.AddColumn(attrName);
            LinkEntity linkent = query.AddLink("new_products_provider", "new_supplier_product", "new_products_providerid", JoinOperator.Inner);
            linkent.LinkCriteria.Conditions.Add(new ConditionExpression("new_provider", ConditionOperator.Equal, supplierId));
            linkent.LinkCriteria.Conditions.Add(new ConditionExpression("new_provider_product", ConditionOperator.Equal, productId));
            result = service.RetrieveMultiple(query);
            return result;
        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("GetAllStationNoTax!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }
       
    }


    internal static bool IfExistsInvoiceDetail(CrmServiceClient service, string invoiceNumber, string carNumber, out SortedDictionary<string, string> invoiceParams)
    {
        #region Declarations

        string invoiceN = invoiceNumber;
        string carN = carNumber;
        SortedDictionary<string, string> attr_value;
        EntityCollection result;

        #endregion Declarations

        //find invoice GUID - we're sure it exists - checked in priviose function call
        attr_value = new SortedDictionary<string, string>();
        attr_value.Add("new_misparheshbonit", invoiceN);

        result = Factory.BusinessEntityByAttribute(service, "invoice", attr_value);
        Invoice entity = null;

        if (result.Entities.Count > 0)
        {
            entity = result.Entities[0].ToEntity<Invoice>();
            string invoiceGuid = entity.InvoiceId.ToString();
            string invName = entity.Name;

            //transmit GUID & name to for creation with output dictionary parametr 
            invoiceParams = new SortedDictionary<string, string>();
            invoiceParams.Add("carid", invoiceGuid);
            invoiceParams.Add("name", invName);

            //check if invoice detail exists
            attr_value = null;
            attr_value = new SortedDictionary<string, string>();

            attr_value.Add("invoiceid", invoiceGuid.ToString());
            result = Factory.BusinessEntityByAttribute(service, "invoicedetail", attr_value);
            InvoiceDetail entity1 = null;
            if (result.Entities.Count > 0)
            {
                for (int i = 0; i < result.Entities.Count; i++)
                {
                    entity1 = result.Entities[i].ToEntity<InvoiceDetail>();
                    if (entity1.new_rehev.Name == carN)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        //outGuid = new Guid("00000000-0000-0000-0000-000000000000");
        invoiceParams = null;
        return false;
    }

    internal static bool IfEntityExistsMultiParams(CrmServiceClient service, string entityName, SortedDictionary<string, string> attr_value)
    {
        bool answer = false;
        int i = 0;
        EntityCollection result = null;

        try
        {
            ConditionExpression[] conditions = new ConditionExpression[attr_value.Count];

            //creating condition genery
            foreach (KeyValuePair<string, string> kvp in attr_value)
            {
                conditions[i] = new ConditionExpression();
                conditions[i].AttributeName = kvp.Key;
                conditions[i].Operator = ConditionOperator.Equal;
                conditions[i].Values.Add(kvp.Value);
                i++;

            }


            FilterExpression filter = new FilterExpression();
            filter.FilterOperator = LogicalOperator.And;
            filter.Conditions.AddRange(conditions);



            QueryExpression query = new QueryExpression();
            query.ColumnSet.AllColumns = true;
            query.EntityName = entityName.ToString();
            query.Criteria = filter;


            result = service.RetrieveMultiple(query);

            if (result.Entities.Count > 0)
            {
                answer = true;
            }

        }
        catch (System.Web.Services.Protocols.SoapException s)
        {
            throw new Exception("Wrong plugin execution!\n" + s.Message + "\n" + s.StackTrace + s.Data);
        }


        return answer;
    }

    internal static decimal MaamValueOfPeriod(CrmServiceClient service, string taarihHisbonit)
    {
        EntityCollection result = null;
        decimal maam = 0;
        DateTime date = DateTime.Parse(taarihHisbonit);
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

    internal static void CreateCostCenter(CrmServiceClient service, Guid accountid, DateTime? metaarich, DateTime? adtaarih, EntityReference i_Owner, string ccid)
    {
        //create new cost center
        New_costcenter newCostCenter = new New_costcenter();
        newCostCenter.new_nahag = new EntityReference("account", accountid);
        newCostCenter.New_metaarih = metaarich;
        if (adtaarih != null)
        {
            newCostCenter.New_adtaarih = adtaarih;
        }

        newCostCenter.OwnerId = i_Owner;
        newCostCenter.New_name = ccid;
        service.Create(newCostCenter);
    }

    internal static void CreateCostCenter(CrmServiceClient service, Guid accountid, DateTime metaarich, DateTime adtaarih, EntityReference i_Owner, string ccid, bool i_Status)
    {
        //create new cost center
        New_costcenter newCostCenter = new New_costcenter();
        newCostCenter.new_nahag = new EntityReference("account", accountid);
        newCostCenter.New_metaarih = metaarich;
        newCostCenter.New_status = i_Status;
        
        if (adtaarih != null)
        {
            newCostCenter.New_adtaarih = adtaarih;
        }

        newCostCenter.OwnerId = i_Owner;
        newCostCenter.New_name = ccid;
        service.Create(newCostCenter);
    }

    #endregion Queries


    #region Functions


    internal static SortedDictionary<string, string> ReadFromConfig(List<string> names)
    {
        SortedDictionary<string, string> results = new SortedDictionary<string, string>();
        string val = "";
        string k = "";


        foreach (string s in names)
        {
            if ((val = ConfigurationManager.AppSettings[s]) != null)
            {
                //remove " ' " from start & end of key
                if (s.Trim().Length != 0)
                {
                    k = s;
                    k = k.Remove(k.Length - 1, 1);
                    k = k.Remove(0, 1);
                }

                try
                {
                    results.Add(k, val);
                }
                catch (Exception) { continue; }
            }
        }
        return results;
    }

    internal static void WriteLogToIISdirectory(SortedDictionary<string, string> dictionary, string path)
    {
        AppSettingsReader appr = new AppSettingsReader();
        string fileName = appr.GetValue("fileName", typeof(string)).ToString();

        string _path = path + fileName;
        //delete previuse one
        File.Delete(_path);


        FileStream fs = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.Write);

        StreamWriter sw = new StreamWriter(fs);

        try
        {
            foreach (KeyValuePair<string, string> logLine in dictionary)
            {
                sw.WriteLine(System.String.Format("{0}: {1}.", logLine.Key, logLine.Value));
            }
        }
        finally
        {
            sw.Flush();
            sw.Close();
        }

    }
    internal static void WriteLogDebug(string msg)
    {
        FileStream fs;
        StreamWriter sw = null;
        try
        {
            AppSettingsReader appr = new AppSettingsReader();

            string directoryPath = appr.GetValue("debugLogPath", typeof(string)).ToString();
            string DebugMessages = appr.GetValue("DebugMessages", typeof(string)).ToString();

            if (DebugMessages == "1")
            {
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                string fileFullPath = directoryPath + "\\debug.txt";
                fs = new FileStream(fileFullPath, FileMode.Append, FileAccess.Write);

                sw = new StreamWriter(fs);
                //StreamWriter sw = 
                //File.AppendText(appr.GetValue("logFilePath", typeof(string)) + "\\Logfile.txt"); 
                try
                {
                    sw.WriteLine(msg);
                }
                finally
                {

                }
            }
        }
        catch
        {
        }
        finally
        {
            if (sw != null)
            {
                sw.Flush();
                sw.Close();
            }
        }
    }
    internal static void WriteLog(SortedDictionary<string, string> dictionary)
    {
        AppSettingsReader appr = new AppSettingsReader();


        string filePath = appr.GetValue("logFilePath", typeof(string)).ToString();
        string directoryPath = appr.GetValue("logDirectoryPath", typeof(string)).ToString();


        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);

        StreamWriter sw = new StreamWriter(fs);
        //StreamWriter sw = 
        //File.AppendText(appr.GetValue("logFilePath", typeof(string)) + "\\Logfile.txt"); 
        try
        {
            foreach (KeyValuePair<string, string> logLine in dictionary)
            {
                sw.WriteLine(System.String.Format("{0}: {1}.", logLine.Key, logLine.Value));
            }
        }
        finally
        {
            sw.Flush();
            sw.Close();
        }

    }

    internal static byte[] ReadLogBytes(string path)
    {

        AppSettingsReader appr = new AppSettingsReader();
        string fileName = appr.GetValue("fileName", typeof(string)).ToString();

        string _path = path + fileName;


        StreamReader sr = new StreamReader(_path, Encoding.GetEncoding(1255));

        string logContent = sr.ReadToEnd();
        byte[] downloadBytes = Encoding.GetEncoding(1255).GetBytes(logContent);

        return downloadBytes;

    }

    internal static string DefaultHelper(string entityName)
    {

        string result = null;

        using (CrmServiceClient service = Factory.GetCrmService())
        {
            EntityCollection results = null;
            SortedDictionary<string, string> parameters = new SortedDictionary<string, string>();


            switch (entityName)
            {
                case "account":
                    {
                        parameters.Add("name", "11111111");
                    }
                    break;
                case "pricelevel":
                    {
                        parameters.Add("name", "מחירון ברירת מחדל");
                    }
                    break;
                case "transactioncurrency":
                    {
                        parameters.Add("currencyname", "שקל חדש");
                    }
                    break;
                case "uom":
                    {
                        parameters.Add("name", "יחידה");
                    }
                    break;
                case "new_costcenter":
                    {
                        parameters.Add("new_name", "111111111");
                    }
                    break;


            }

            results = BusinessEntityByAttribute(service, entityName, parameters);
            if (results.Entities.Count > 0)
            {
                result = results.Entities[0].Id.ToString();
            }
        }

        return result;
    }

    internal static New_Sapakim Providers(EntityCollection providers, string invoiceType)
    {
        //find correct provider(sapak)
        New_Sapakim entity = null;
        for (int i = 0; i < providers.Entities.Count; i++)
        {
            entity = providers.Entities[i].ToEntity<New_Sapakim>();
            if (entity.New_name == invoiceType)
            {
                return entity;
            }
        }

        return entity;
    }


    #endregion Functions


    #region Converters


    internal static SortedDictionary<string, string> RowCellToHash(System.Data.DataRow[] dr, int cellNumber)
    {
        SortedDictionary<string, string> result = new SortedDictionary<string, string>();

        for (int i = 0; i < dr.Length; i++)
        {
            if (!result.ContainsKey(dr[i][cellNumber].ToString()))
            {
                result.Add(dr[i][cellNumber].ToString(), dr[i][cellNumber + 1].ToString());
            }
        }

        return result;
    }

    //converts taarihKnya from "090415"(yymmdd) to the last date of the given month
    internal static DateTime SonolDatesLastMonthDay(string input)
    {
        DateTime result = new DateTime();
        int NofDays = 0;

        NofDays = DateTime.DaysInMonth(ConvertStr_Int("20" + input.Substring(0, 2)), ConvertStr_Int(input.Substring(2, 2)));

        result = new DateTime(ConvertStr_Int("20" + input.Substring(0, 2)), ConvertStr_Int(input.Substring(2, 2)), NofDays);

        return result;
    }

    //converts taarihKnya from "090415"(yymmdd) to datetime
    internal static DateTime SonolDates(string input)
    {
        DateTime result = new DateTime();

        result = new DateTime(ConvertStr_Int("20" + input.Substring(0, 2)), ConvertStr_Int(input.Substring(2, 2)), ConvertStr_Int(input.Substring(4, 2)));

        return result;
    }

    //converts taarihKnya from "20100301"(yymmdd) to the last date of the given month
    internal static DateTime PazDatesLastMonthDay(string input)
    {
        DateTime result = new DateTime();
        int NofDays = 0;

        NofDays = DateTime.DaysInMonth(ConvertStr_Int(input.Substring(0, 4)), ConvertStr_Int(input.Substring(4, 2)));

        result = new DateTime(ConvertStr_Int(input.Substring(0, 4)), ConvertStr_Int(input.Substring(4, 2)), NofDays);

        return result;
    }

    //converts taarihKnya from "20100301"(yymmdd) to datetime
    internal static DateTime PazDates(string input)
    {
        DateTime result = new DateTime();

        result = new DateTime(ConvertStr_Int(input.Substring(0, 4)), ConvertStr_Int(input.Substring(4, 2)), ConvertStr_Int(input.Substring(6, 2)));

        return result;
    }

    //converts taarihTikun from "1/2009"(month/year) to the last date of the given month
    internal static DateTime MonthYear_ToDate(string input)
    {
        DateTime result = new DateTime();
        int NofDays = 0;

        char[] delimeter = new char[] { '/' };
        string[] rowsIn = input.Split(delimeter);

        NofDays = DateTime.DaysInMonth(ConvertStr_Int(rowsIn[1]), ConvertStr_Int(rowsIn[0]));

        result = new DateTime(ConvertStr_Int(rowsIn[1]), ConvertStr_Int(rowsIn[0]), NofDays);

        //return result.ToShortDateString();
        return result;

    }

    // replace (") in hebrew for  (' ').
    internal static string ReplacePcick(string S)
    {
        bool ok = false;
        int position;
        string oldS, newS, justS, insS;

        if (S == "")
        {
            return "";
        }
        oldS = S;
        justS = "";

        while ((position = oldS.IndexOf("\"\"")) >= 0)
        {

            newS = oldS.Substring(0, position + 1);
            oldS = oldS.Substring(position + 1);

            insS = newS.Insert(position + 1, "'");
            justS += insS;
            ok = true;
        }

        if (ok)
        {
            justS += oldS;
        }
        else return oldS;

        return justS;
    }

    //parce  % to decimal
    internal static decimal Maam(string maam)
    {
        string _maam = maam;
        string m = null;
        decimal result = 0;

        for (int i = 0; i < _maam.Length; i++)
        {
            if (_maam[i] == '%')
            {
                break;
            }
            m += _maam[i];
        }
        try
        {
            result = Convert.ToDecimal(m);
        }
        catch (Exception) { return result; }
        return result;
    }

    //static public DateTime ConvertToCRMDateTime(DateTime dateTime)
    //{
    //    return ConvertToCRMDateTime(dateTime, true);
    //}

    //static public CrmDateTime ConvertToCRMDateTime(DateTime dateTime, bool withTime)
    //{
    //    CrmDateTime crmDateTime = new CrmDateTime();
    //    crmDateTime.date = dateTime.ToShortDateString();

    //    if (withTime)
    //    {
    //        crmDateTime.time = dateTime.ToShortTimeString();
    //        //dateTime = dateTime.AddHours(offset.Hours);

    //        TimeSpan offset = TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
    //        string sOffset = string.Empty;
    //        if (offset.Hours < 0)
    //        {
    //            sOffset = "-" + (offset.Hours * -1).ToString().PadLeft(2, '0');
    //        }
    //        else
    //        {
    //            sOffset = "+" + offset.Hours.ToString().PadLeft(2, '0');
    //        }

    //        sOffset += offset.Minutes.ToString().PadLeft(2, '0');

    //        crmDateTime.Value = dateTime.ToString(string.Format("yyyy-MM-ddTHH:mm:ss{0}", sOffset));
    //    }
    //    else
    //    {
    //        crmDateTime.Value = dateTime.ToString("yyyy-MM-dd");
    //    }
    //    return crmDateTime;
    //}

    //static public CrmDateTime ConvertToCRMDateTimeCostCenter(DateTime dateTime)
    //{
    //    CrmDateTime crmDateTime = new CrmDateTime();
    //    crmDateTime.date = dateTime.ToShortDateString();

    //    TimeSpan offset = TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
    //    string sOffset = string.Empty;
    //    if (offset.Hours < 0)
    //    {
    //        sOffset = "-" + (offset.Hours * -1).ToString().PadLeft(2, '0');
    //    }
    //    else
    //    {
    //        sOffset = "+" + offset.Hours.ToString().PadLeft(2, '0');
    //    }

    //    sOffset += offset.Minutes.ToString().PadLeft(2, '0');

    //    crmDateTime.Value = String.Format("{0}T00:00:00{1}", dateTime.ToString("yyyy-MM-dd"), sOffset);
    //    return crmDateTime;
    //}

    //makes spaces between words equal to only space
    internal static string StringSpaceCorrector(string incomeString)
    {
        string result = null;
        char space = ' ';
        string currentString = incomeString.Trim();

        if (incomeString != null)
        {
            for (int i = 0; i < currentString.Length; i++)
            {
                if (currentString[i] == space && currentString[i + 1] == space) i++;
                result += currentString[i];
            }
        }

        return result;
    }

    internal static decimal ConvertStr_Dec(string IncomValue)
    {
        decimal OutcomValue = 0;
        bool result = false;

        if (IncomValue != null)
        {
            result = Decimal.TryParse(IncomValue, out OutcomValue);
            //OutcomValue = Convert.ToDecimal(IncomValue);
        }
        return OutcomValue;
    }

    internal static int ConvertStr_Int(string IncomValue)
    {
        int OutcomValue = 0;
        bool result = false;

        if (IncomValue != null)
        {
            result = Int32.TryParse(IncomValue, out OutcomValue);
        }
        return OutcomValue;
    }

    //internal static Entity Converter(Entity entity, Type entType)
    //{
    //    string coreEntityName = entity.LogicalName;

    //    ConstructorInfo init = entType.GetConstructor(new Type[] { });
    //    object ent = init.Invoke(new object[] { });

    //    foreach (KeyValuePair<string, object> p in entity.Attributes)
    //    {
    //        PropertyInfo entProp = entType.GetProperty(p.Name);
    //        if (null == entProp)
    //        {
    //            Console.WriteLine("Could not find attribute {0} on entity {1}.", p.Name, coreEntityName);
    //        }
    //        else
    //        {
    //            entProp.SetValue(ent, GetAttribute(entity, p.Name), null);
    //        }
    //    }
    //    return (Entity)ent;
    //}

    //removes "-" from license plate's numbers string representation
    internal static string LicensePlateCorrector(string carNumber)
    {
        string result = null;

        char[] delimeters = { '-', ' ' };
        string[] numberPart = carNumber.Split(delimeters, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < numberPart.Length; i++)
        {
            result += numberPart[i];
        }
     
        return result;
    }

    internal static string TurnOutString(string input)
    {
        StringBuilder sb = new StringBuilder(input.Length, input.Length);

        if (input != null)
        {
            for (int i = input.Length - 1; i >= 0; i--)
            {
                sb.Append(input[i]);
            }
        }

        return sb.ToString();
    }


    #endregion Converters


    #region Helpers

    internal static List<string> InvoiceNumbersCollection(System.Data.DataRow[] tempRowsSet, int columnNumber)
    {
        List<string> result = new List<string>();
        string current = "";

        if (tempRowsSet != null)
        {
            for (int i = 0; i < tempRowsSet.Length; i++)
            {
                current = tempRowsSet[i][columnNumber].ToString();
                if (!result.Contains(current))
                {
                    result.Add(current);
                }
            }
        }

        return result;
    }

    internal static string AddDelimetersDateString(string dataString)
    {
        string result = "";
        result += dataString.Substring(0, 2).Trim() + "/";
        result += dataString.Substring(2, 2).Trim() + "/";
        result += dataString.Substring(4, 4);
        return result;

    }

    //internal static object GetAttribute(Entity entity, string attribute)
    //{
    //    if (entity.GetType() == typeof(Entity))
    //    {
    //        Entity de = (Entity)entity;
    //        foreach (Property prop in de.Properties)
    //        {
    //            if (prop.Name == attribute)
    //            {
    //                PropertyInfo propInfo = prop.GetType().GetProperty("Value");
    //                return propInfo.GetValue(prop, null);
    //            }
    //        }
    //        return null;
    //    }
    //    else
    //    {
    //        PropertyInfo propInfo = entity.GetType().GetProperty(attribute);
    //        return propInfo.GetValue(entity, null);
    //    }
    //}

    internal static SystemUser RetrieveCurrentCRMUser(CrmServiceClient service)
    {
        SystemUser result = null;

        // Create the request object.
        WhoAmIRequest userRequest = new WhoAmIRequest();

        // Execute the request.
        WhoAmIResponse user = (WhoAmIResponse)service.Execute(userRequest);

        result = RetrieveCRMUser(service, user.UserId);

        return result;
    }

    internal static SystemUser RetrieveCRMUser(CrmServiceClient service, Guid userId)
    {
        SystemUser result = null;

        Entity ent = service.Retrieve(SystemUser.EntityLogicalName, userId, new ColumnSet(true));
        result = ent.ToEntity<SystemUser>();

        return result;
    }


    #endregion Helpers


    internal static int GetFuelTypePKIndex(string sugDelek)
    {
        switch (sugDelek)
        {
            case "91": { return 1; }
            case "50":
            case "050":
                { return 50; }
            case "96": { return 2; }
            case "ñåìø": { return 3; }
            case "95":
            case "095": 
                { return 4; }
            case "ãì÷ îòåøá": { return 5; }
            case "98": { return 6; }
            case "ðèåì 91": { return 7; }
            case "ãîé ëøèéñ": { return 8; }
            default: { return 8; }
        }
    }
}