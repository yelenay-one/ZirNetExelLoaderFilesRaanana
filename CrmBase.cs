
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Configuration;
using System.Text;

namespace CrmConnector
{
	
	public class CrmBase
	{
		private string crmConnectionString;
        private string currentConnectionString;
        [ThreadStatic]
        private CrmServiceClient service;

		/// <summary>
		///  Create Crm Service Client
		/// </summary>
		public CrmBase() : this(null)
		{

            // crmConnectionString =  ConfigurationManager.ConnectionStrings["CRM_ConnectionString_moran"].ToString();
            crmConnectionString = ConfigurationManager.ConnectionStrings["CRM_ConnectionString"].ToString();
            //!!!!Important    encoding to config instead of CRM_ConnectionString_moran=
            // string tt = Convert.ToBase64String(Encoding.UTF8.GetBytes(crmConnectionString));
            //!!!!Important    decoding from config instead of CRM_ConnectionString_moran=
            //  crmConnectionString = Encoding.UTF8.GetString(Convert.FromBase64String(crmConnectionStringConfig));

        }

		/// <summary>
		///  Create Crm Service Client
		/// </summary>
		/// <param name="crmConnectionString">CRM Connection String (for example: "https://msdn.microsoft.com/en-us/library/mt608573.aspx")</param>
		public CrmBase(string crmConnectionString)
		{
			this.crmConnectionString = crmConnectionString;
		}

        public CrmServiceClient XrmService
		{
			get
			{

                if (service == null)
				{
                    currentConnectionString = crmConnectionString;
                    service = new CrmServiceClient(crmConnectionString);
                }
                //if (currentConnectionString != crmConnectionString)
                //{
                //    currentConnectionString = crmConnectionString;
                //    service = new CrmServiceClient(crmConnectionString);
                //}
				return service;
			}
		}
	}
}
