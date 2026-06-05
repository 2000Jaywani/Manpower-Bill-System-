using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OctaBillsApi
{

    public class ApiError
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }


    public class ApiStatus
    {
        [JsonProperty(PropertyName = "Success", NullValueHandling = NullValueHandling.Ignore, Order = 1)]
        public bool Success { get; set; }
        [JsonProperty(PropertyName = "Errors", NullValueHandling = NullValueHandling.Ignore, Order = 2)]
        public List<ApiError> Errors { get; set; }
    }

    public class IrnResponse : ApiStatus
    {
        [JsonProperty(PropertyName = "AckNo", NullValueHandling = NullValueHandling.Ignore, Order = 3)]
        public string AckNo { get; set; }
        [JsonProperty(PropertyName = "AckTime", NullValueHandling = NullValueHandling.Ignore, Order = 4)]
        public string AckTime { get; set; }
        [JsonProperty(PropertyName = "IrnStatus", NullValueHandling = NullValueHandling.Ignore, Order = 5)]
        public string IrnStatus { get; set; }
        [JsonProperty(PropertyName = "Irn", NullValueHandling = NullValueHandling.Ignore, Order = 6)]
        public string Irn { get; set; }
        [JsonProperty(PropertyName = "SignedInvoice", NullValueHandling = NullValueHandling.Ignore, Order = 7)]
        public string SignedInvoice { get; set; }
        [JsonProperty(PropertyName = "SignedQRCode", NullValueHandling = NullValueHandling.Ignore, Order = 8)]
        public string SignedQRCode { get; set; }
        [JsonProperty(PropertyName = "EwbStatus", NullValueHandling = NullValueHandling.Ignore, Order = 9)]
        public string EwbStatus { get; set; }
        [JsonProperty(PropertyName = "EwbNo", NullValueHandling = NullValueHandling.Ignore, Order = 10)]
        public string EwbNo { get; set; }
        [JsonProperty(PropertyName = "EwbTime", NullValueHandling = NullValueHandling.Ignore, Order = 11)]
        public string EwbTime { get; set; }
        [JsonProperty(PropertyName = "EwbValidTill", NullValueHandling = NullValueHandling.Ignore, Order = 12)]

        public string EwbValidTill { get; set; }
        [JsonProperty(PropertyName = "Distance", NullValueHandling = NullValueHandling.Ignore, Order = 13)]
        public int? Distance { get; set; }
        [JsonProperty(PropertyName = "QRCodeImagePng", NullValueHandling = NullValueHandling.Ignore, Order = 14)]
        public string QRCodeImagePng { get; set; }
        [JsonProperty(PropertyName = "EinvoicePdf", NullValueHandling = NullValueHandling.Ignore, Order = 15)]
        public string EinvoicePdf { get; set; }
        [JsonProperty(PropertyName = "EwbPdf", NullValueHandling = NullValueHandling.Ignore, Order = 16)]
        public string EwbPdf { get; set; }
        [JsonProperty(PropertyName = "CancelTime", NullValueHandling = NullValueHandling.Ignore, Order = 17)]
        public string CancelTime { get; set; }
    }

    public class EwbResponse : ApiStatus
    {
        [JsonProperty(PropertyName = "EwbStatus", NullValueHandling = NullValueHandling.Ignore, Order = 9)]
        public string EwbStatus { get; set; }
        [JsonProperty(PropertyName = "EwbNo", NullValueHandling = NullValueHandling.Ignore, Order = 10)]
        public string EwbNo { get; set; }
        [JsonProperty(PropertyName = "EwbTime", NullValueHandling = NullValueHandling.Ignore, Order = 11)]
        public string EwbTime { get; set; }
        [JsonProperty(PropertyName = "EwbValidTill", NullValueHandling = NullValueHandling.Ignore, Order = 12)]
        public string EwbValidTill { get; set; }
        [JsonProperty(PropertyName = "Distance", NullValueHandling = NullValueHandling.Ignore, Order = 13)]
        public int? Distance { get; set; }
        [JsonProperty(PropertyName = "EwbPdf", NullValueHandling = NullValueHandling.Ignore, Order = 16)]
        public string EwbPdf { get; set; }
        [JsonProperty(PropertyName = "CancelTime", NullValueHandling = NullValueHandling.Ignore, Order = 17)]
        public string CancelTime { get; set; }
    }

    public class CancelResponse : ApiStatus
    {
        [JsonProperty(PropertyName = "CancelTime", NullValueHandling = NullValueHandling.Ignore, Order = 17)]
        public string CancelTime { get; set; }
    }

    public class GstinResponse : ApiStatus
    {
        [JsonProperty(PropertyName = "Gstin", NullValueHandling = NullValueHandling.Ignore, Order = 3)]
        public string Gstin { get; set; }
        [JsonProperty(PropertyName = "TradeName", NullValueHandling = NullValueHandling.Ignore, Order = 4)]
        public string TradeName { get; set; }
        [JsonProperty(PropertyName = "LegalName", NullValueHandling = NullValueHandling.Ignore, Order = 5)]
        public string LegalName { get; set; }
        [JsonProperty(PropertyName = "AddrBnm", NullValueHandling = NullValueHandling.Ignore, Order = 6)]
        public string AddrBnm { get; set; }
        [JsonProperty(PropertyName = "AddrBno", NullValueHandling = NullValueHandling.Ignore, Order = 7)]
        public string AddrBno { get; set; }
        [JsonProperty(PropertyName = "AddrFlno", NullValueHandling = NullValueHandling.Ignore, Order = 8)]
        public string AddrFlno { get; set; }
        [JsonProperty(PropertyName = "AddrSt", NullValueHandling = NullValueHandling.Ignore, Order = 9)]
        public string AddrSt { get; set; }
        [JsonProperty(PropertyName = "AddrLoc", NullValueHandling = NullValueHandling.Ignore, Order = 10)]
        public string AddrLoc { get; set; }
        [JsonProperty(PropertyName = "StateCode", NullValueHandling = NullValueHandling.Ignore, Order = 11)]
        public int? StateCode { get; set; }
        [JsonProperty(PropertyName = "AddrPncd", NullValueHandling = NullValueHandling.Ignore, Order = 12)]
        public int? AddrPncd { get; set; }
        [JsonProperty(PropertyName = "TxpType", NullValueHandling = NullValueHandling.Ignore, Order = 13)]
        public string TxpType { get; set; }
        [JsonProperty(PropertyName = "Status", NullValueHandling = NullValueHandling.Ignore, Order = 14)]
        public string Status { get; set; }
        [JsonProperty(PropertyName = "BlkStatus", NullValueHandling = NullValueHandling.Ignore, Order = 15)]
        public string BlkStatus { get; set; }
    }


    public class OctaBillsApiClient
    {
        public static class Url
        {
            public const string GenerateIrn = "/generateirn?qrcode={0}&pdf={1}";
            public const string CancelIrn = "/cancelirn?gstin={0}";
            public const string GetIrn = "/getirn?gstin={0}&irn={1}&qrcode={2}&pdf={3}";
            public const string GetIrnByDoc = "/getirnbydoc?gstin={0}&doctype={1}&docno={2}&docdate={3}&qrcode={4}&pdf={5}";
            public const string GenerateEwbByIrn = "/generateewbbyirn?gstin={0}&pdf={1}";
            public const string CancelEwb = "/cancelewb?gstin={0}";
            public const string GetEwbByIrn = "/getewbbyirn?gstin={0}&irn={1}&pdf={2}";
            public const string GetGstin = "/getgstin?gstin={0}&partygstin={1}";
        }

        private string BaseURL { get; set; }

        private readonly RestClient mClient;

        static OctaBillsApiClient()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
        }

        public OctaBillsApiClient(string keyId, string keySecret)
        {
            BaseURL = @"https://bills.octagst.com/api/einvoice";

            mClient = new RestClient(BaseURL);
            mClient.Authenticator = new HttpBasicAuthenticator(keyId, keySecret);
        }

        public OctaBillsApiClient(string host, int port, string userName, string password)
        {
            BaseURL = string.Format("https://{0}:{1}/json-api/einvoice", host, port);
            
            mClient = new RestClient(BaseURL);
            mClient.Authenticator = new HttpBasicAuthenticator(userName, password);

        }

        public IrnResponse GenerateIrn(JDocument doc, bool needQrCodeImage, bool needPdf)
        {
            var resource = string.Format(Url.GenerateIrn, needQrCodeImage ? "yes" : "no", needPdf ? "yes" : "no");

            var request = new RestRequest(resource, Method.POST);

            var payload = JsonConvert.SerializeObject(doc);

            request.AddParameter("application/json", payload, ParameterType.RequestBody);

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<IrnResponse>(response.Content);

            return result;
        }


        public CancelResponse CancelIrn(string gstin, JCancelRequest cancelRequest)
        {
            var resource = string.Format(Url.CancelIrn, gstin);

            var request = new RestRequest(resource, Method.POST);

            var payload = JsonConvert.SerializeObject(cancelRequest);

            request.AddParameter("application/json", payload, ParameterType.RequestBody);

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<CancelResponse>(response.Content);

            return result;
        }

        public IrnResponse GetIrn(string gstin, string irn, bool needQrCodeImage, bool needPdf)
        {
            var resource = string.Format(Url.GetIrn, gstin, irn, needQrCodeImage ? "yes" : "no", needPdf ? "yes" : "no");

            var request = new RestRequest(resource, Method.GET);

            request.RequestFormat = DataFormat.Json;

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<IrnResponse>(response.Content);

            return result;
        }

        public IrnResponse GetIrnByDoc(string gstin, string docType, string docNo, string docDate, bool needQrCodeImage, bool needPdf)
        {
            var resource = string.Format(Url.GetIrnByDoc, gstin, docType, docNo, docDate, needQrCodeImage ? "yes" : "no", needPdf ? "yes" : "no");

            var request = new RestRequest(resource, Method.GET);

            request.RequestFormat = DataFormat.Json;

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<IrnResponse>(response.Content);

            return result;
        }


        public EwbResponse GenerateEwbByIrn(string gstin, JEwbInfo ewbInfo, bool needPdf)
        {
            var resource = string.Format(Url.GenerateEwbByIrn, gstin, needPdf ? "yes" : "no");

            var request = new RestRequest(resource, Method.POST);

            var payload = JsonConvert.SerializeObject(ewbInfo);

            request.AddParameter("application/json", payload, ParameterType.RequestBody);

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<EwbResponse>(response.Content);

            return result;
        }


        public CancelResponse CancelEwb(string gstin, JCancelEwbRequest cancelRequest)
        {
            var resource = string.Format(Url.CancelEwb, gstin);

            var request = new RestRequest(resource, Method.POST);

            var payload = JsonConvert.SerializeObject(cancelRequest);

            request.AddParameter("application/json", payload, ParameterType.RequestBody);

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<CancelResponse>(response.Content);

            return result;
        }



        public EwbResponse GetEwbByIrn(string gstin, string irn, bool needPdf)
        {
            var resource = string.Format(Url.GetEwbByIrn, gstin, irn, needPdf ? "yes" : "no");

            var request = new RestRequest(resource, Method.GET);

            request.RequestFormat = DataFormat.Json;

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<EwbResponse>(response.Content);

            return result;
        }


        public GstinResponse GetGstin(string gstin, string partyGstin)
        {
            var resource = string.Format(Url.GetGstin, gstin, partyGstin);

            var request = new RestRequest(resource, Method.GET);

            request.RequestFormat = DataFormat.Json;

            var response = mClient.Execute(request);

            if (response.ErrorException != null)
                throw new Exception(response.ErrorException.Message);

            if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Accepted))
                throw new Exception(string.Format("API failed. Http Error: Status Code : {0}, Message : {1} ", response.StatusCode, response.ErrorMessage));

            var result = JsonConvert.DeserializeObject<GstinResponse>(response.Content);

            return result;
        }


    }
}