
namespace ZirNetExelLoader.ZirNet
{
    using System.Diagnostics;
    using System.Web.Services;
    using System.ComponentModel;
    using System.Web.Services.Protocols;
    using System;
    using System.Xml.Serialization;

    using ZirNetExelLoader.ZirNet;
    using ZirNetExelLoader.Properties;


    public partial class CrmService : System.Web.Services.Protocols.SoapHttpClientProtocol
    {
        protected override System.Net.WebRequest GetWebRequest(Uri uri)
        {
            System.Net.HttpWebRequest webRequest = (System.Net.HttpWebRequest)base.GetWebRequest(uri);
            webRequest.KeepAlive = false; 
            webRequest.ProtocolVersion = System.Net.HttpVersion.Version10; 
            return webRequest;
        }
    }
}