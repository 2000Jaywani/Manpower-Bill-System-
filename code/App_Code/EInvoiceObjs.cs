using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OctaBillsApi
{
	public class JTxnInfo
	{
		[JsonProperty(PropertyName = "TaxSch")]
		public string TaxScheme { get; set; }

		[JsonProperty(PropertyName = "SupTyp")]
		public string SupplyType { get; set; }

		[JsonProperty(PropertyName = "RegRev")]
		public string IsRcmApplied { get; set; }

		[JsonProperty(PropertyName = "EcmGstin", NullValueHandling = NullValueHandling.Ignore)]
		public string EcommerceGstin { get; set; }

		[JsonProperty(PropertyName = "IgstOnIntra", NullValueHandling = NullValueHandling.Ignore)]
		public string IsIgstOnIntraStateSupply { get; set; }
	}

	public class JDocInfo
	{
		[JsonProperty(PropertyName = "Typ")]
		public string DocType { get; set; }

		[JsonProperty(PropertyName = "No")]
		public string DocNo { get; set; }

		[JsonProperty(PropertyName = "Dt")]
		public string DocDate { get; set; }
	}

	public class JContactInfo
	{
		[JsonProperty(PropertyName = "Gstin", NullValueHandling = NullValueHandling.Ignore)]
		public string Gstin { get; set; }

		[JsonProperty(PropertyName = "LglNm", NullValueHandling = NullValueHandling.Ignore)]
		public string LegalName { get; set; }

		[JsonProperty(PropertyName = "TrdNm", NullValueHandling = NullValueHandling.Ignore)]
		public string TradeName { get; set; }

		[JsonProperty(PropertyName = "Nm", NullValueHandling = NullValueHandling.Ignore)]
		public string EntityName { get; set; } //ShipFrom

		[JsonProperty(PropertyName = "Pos", NullValueHandling = NullValueHandling.Ignore)]
		public string PlaceOfSupply { get; set; } //Buyer

		[JsonProperty(PropertyName = "Addr1")]
		public string Addr1 { get; set; }

		[JsonProperty(PropertyName = "Addr2", NullValueHandling = NullValueHandling.Ignore)]
		public string Addr2 { get; set; }

		[JsonProperty(PropertyName = "Loc")]
		public string Location { get; set; }

		[JsonProperty(PropertyName = "Pin")]
		public int? PinCode { get; set; }

		[JsonProperty(PropertyName = "Stcd", NullValueHandling = NullValueHandling.Ignore)]
		public string StateCode { get; set; }

		[JsonProperty(PropertyName = "Ph", NullValueHandling = NullValueHandling.Ignore)]
		public string PhoneNo { get; set; }

		[JsonProperty(PropertyName = "Em", NullValueHandling = NullValueHandling.Ignore)]
		public string Email { get; set; }
	}

	public class JBatchInfo
	{
		[JsonProperty(PropertyName = "Nm", NullValueHandling = NullValueHandling.Ignore)]
		public string BatchName { get; set; }

		[JsonProperty(PropertyName = "ExpDt")]
		public string ExpiryDate { get; set; }

		[JsonProperty(PropertyName = "WrDt")]
		public string WarrantyDate { get; set; }
	}

	public class JItemAttribute
	{
		[JsonProperty(PropertyName = "Nm")]
		public string Name { get; set; }

		[JsonProperty(PropertyName = "Val")]
		public string Value { get; set; }

	}
	public class JLineItem
	{
		[JsonProperty(PropertyName = "SlNo")]
		public string SrNo { get; set; }

		[JsonProperty(PropertyName = "PrdDesc", NullValueHandling = NullValueHandling.Ignore)]
		public string ProductDescription { get; set; }

		[JsonProperty(PropertyName = "IsServc")]
		public string IsService { get; set; }

		[JsonProperty(PropertyName = "HsnCd")]
		public string Hsn { get; set; }

		[JsonProperty(PropertyName = "Barcde", NullValueHandling = NullValueHandling.Ignore)]
		public string BarCode { get; set; }

		[JsonProperty(PropertyName = "Qty", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Qty { get; set; }

		[JsonProperty(PropertyName = "FreeQty", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? FreeQty { get; set; }

		[JsonProperty(PropertyName = "Unit")]
		public string Uqc { get; set; }

		[JsonProperty(PropertyName = "UnitPrice")]
		public decimal? UnitPrice { get; set; }

		//ItemGrossValue = Qty * UnitPrice 
		[JsonProperty(PropertyName = "TotAmt")]
		public decimal? ItemGrossValue { get; set; }

		[JsonProperty(PropertyName = "Discount", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Discount { get; set; }

		[JsonProperty(PropertyName = "PreTaxVal", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? PreTaxValue { get; set; }

		[JsonProperty(PropertyName = "AssAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? TaxableValue { get; set; }

		[JsonProperty(PropertyName = "GstRt")]
		public decimal? GstRate { get; set; }

		[JsonProperty(PropertyName = "IgstAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Igst { get; set; }

		[JsonProperty(PropertyName = "CgstAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Cgst { get; set; }

		[JsonProperty(PropertyName = "SgstAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Sgst { get; set; }

		[JsonProperty(PropertyName = "CesRt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? CessRate { get; set; }

		[JsonProperty(PropertyName = "CesAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Cess { get; set; }

		[JsonProperty(PropertyName = "CesNonAdvlAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? CessNonAdVol { get; set; }

		[JsonProperty(PropertyName = "StateCesRt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? StateCessRate { get; set; }

		[JsonProperty(PropertyName = "StateCesAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? StateCess { get; set; }

		[JsonProperty(PropertyName = "StateCesNonAdvlAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? StateCessNonAdVol { get; set; }

		[JsonProperty(PropertyName = "OthChrg", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? OtherCharges { get; set; }

		[JsonProperty(PropertyName = "TotItemVal")]
		public decimal? Total { get; set; }

		[JsonProperty(PropertyName = "OrdLineRef", NullValueHandling = NullValueHandling.Ignore)]
		public string OrderLineReference { get; set; }

		[JsonProperty(PropertyName = "OrgCntry", NullValueHandling = NullValueHandling.Ignore)]
		public string OriginCountryCode { get; set; }

		[JsonProperty(PropertyName = "PrdSlNo", NullValueHandling = NullValueHandling.Ignore)]
		public string ProductSrMo { get; set; }

		[JsonProperty(PropertyName = "BchDtls", NullValueHandling = NullValueHandling.Ignore)]
		public JBatchInfo BatchInfo { get; set; }

		[JsonProperty(PropertyName = "AttribDtls", NullValueHandling = NullValueHandling.Ignore)]
		public List<JItemAttribute> Attributes { get; set; }
	}

	public class JDocSummary
	{
		[JsonProperty(PropertyName = "AssVal")]
		public decimal TaxableValue { get; set; }

		[JsonProperty(PropertyName = "CgstVal")]
		public decimal Cgst { get; set; }

		[JsonProperty(PropertyName = "SgstVal")]
		public decimal Sgst { get; set; }

		[JsonProperty(PropertyName = "IgstVal")]
		public decimal Igst { get; set; }

		[JsonProperty(PropertyName = "CesVal")]
		public decimal Cess { get; set; }

		[JsonProperty(PropertyName = "StCesVal")]
		public decimal StateCess { get; set; }

		[JsonProperty(PropertyName = "Discount", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? Discount { get; set; }

		[JsonProperty(PropertyName = "OthChrg", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? OtherCharges { get; set; }

		[JsonProperty(PropertyName = "RndOffAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? RoundingOff { get; set; }

		[JsonProperty(PropertyName = "TotInvVal")]
		public decimal? DocValue { get; set; }

		[JsonProperty(PropertyName = "TotInvValFc", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? DocValueForeign { get; set; }
	}

	public class JPaymentInfo
	{
		[JsonProperty(PropertyName = "Nm", NullValueHandling = NullValueHandling.Ignore)]
		public string PayeeName { get; set; }

		[JsonProperty(PropertyName = "AccDet", NullValueHandling = NullValueHandling.Ignore)]
		public string AccountDetails { get; set; }

		[JsonProperty(PropertyName = "Mode", NullValueHandling = NullValueHandling.Ignore)]
		public string PaymentMode { get; set; }

		[JsonProperty(PropertyName = "FinInsBr", NullValueHandling = NullValueHandling.Ignore)]
		public string BranchIfscCode { get; set; }

		[JsonProperty(PropertyName = "PayTerm", NullValueHandling = NullValueHandling.Ignore)]
		public string PaymentTerms { get; set; }

		[JsonProperty(PropertyName = "PayInstr", NullValueHandling = NullValueHandling.Ignore)]
		public string PaymentInstructions { get; set; }

		[JsonProperty(PropertyName = "CrTrn", NullValueHandling = NullValueHandling.Ignore)]
		public string CreditTransfer { get; set; }

		[JsonProperty(PropertyName = "DirDr", NullValueHandling = NullValueHandling.Ignore)]
		public string DirectDebit { get; set; }

		[JsonProperty(PropertyName = "CrDay", NullValueHandling = NullValueHandling.Ignore)]
		public int? CreditDays { get; set; }

		[JsonProperty(PropertyName = "PaidAmt", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? AmountPaid { get; set; }

		[JsonProperty(PropertyName = "PaymtDue", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? AmountDue { get; set; }
	}


	public class JDocPeriodInfo
	{
		[JsonProperty(PropertyName = "InvStDt")]
		public string StartDate { get; set; }

		[JsonProperty(PropertyName = "InvEndDt")]
		public string EndDate { get; set; }
	}

	public class JPrecedingDoc
	{
		[JsonProperty(PropertyName = "InvNo")]
		public string DocNo { get; set; }

		[JsonProperty(PropertyName = "InvDt")]
		public string DocDate { get; set; }

		[JsonProperty(PropertyName = "OthRefNo", NullValueHandling = NullValueHandling.Ignore)]
		public string OtherRefNo { get; set; }
	}

	public class JReference
	{
		[JsonProperty(PropertyName = "RecAdvRefr", NullValueHandling = NullValueHandling.Ignore)]
		public string ReceiptAdviceNo { get; set; }

		[JsonProperty(PropertyName = "RecAdvDt", NullValueHandling = NullValueHandling.Ignore)]
		public string ReceiptAdviceDate { get; set; }

		[JsonProperty(PropertyName = "TendRefr", NullValueHandling = NullValueHandling.Ignore)]
		public string LotBatchRefNo { get; set; }

		[JsonProperty(PropertyName = "ContrRefr", NullValueHandling = NullValueHandling.Ignore)]
		public string ContractRefNo { get; set; }

		[JsonProperty(PropertyName = "ExtRefr", NullValueHandling = NullValueHandling.Ignore)]
		public string ExternalRefNo { get; set; }

		[JsonProperty(PropertyName = "ProjRefr", NullValueHandling = NullValueHandling.Ignore)]
		public string ProjectRefNo { get; set; }

		[JsonProperty(PropertyName = "PORefr", NullValueHandling = NullValueHandling.Ignore)]
		public string PORefNo { get; set; }

		[JsonProperty(PropertyName = "PORefDt", NullValueHandling = NullValueHandling.Ignore)]
		public string PORefDate { get; set; }
	}

	public class JSupportingDoc
	{
		[JsonProperty(PropertyName = "Url", NullValueHandling = NullValueHandling.Ignore)]
		public string Url { get; set; }

		[JsonProperty(PropertyName = "Docs", NullValueHandling = NullValueHandling.Ignore)]
		public string Contents { get; set; }

		[JsonProperty(PropertyName = "Info", NullValueHandling = NullValueHandling.Ignore)]
		public string AdditionalInfo { get; set; }
	}


	public class JReferenceInfo
	{
		[JsonProperty(PropertyName = "InvRm", NullValueHandling = NullValueHandling.Ignore)]
		public string Remarks { get; set; }

		[JsonProperty(PropertyName = "DocPerdDtls", NullValueHandling = NullValueHandling.Ignore)]
		public JDocPeriodInfo DocPeriodInfo { get; set; }

		[JsonProperty(PropertyName = "PrecDocDtls", NullValueHandling = NullValueHandling.Ignore)]
		public List<JPrecedingDoc> PrecedingDocs { get; set; }

		[JsonProperty(PropertyName = "ContrDtls", NullValueHandling = NullValueHandling.Ignore)]
		public List<JReference> References { get; set; }
	}


	public class JExportInfo
	{
		[JsonProperty(PropertyName = "ShipBNo", NullValueHandling = NullValueHandling.Ignore)]
		public string ShippingBillNo { get; set; }

		[JsonProperty(PropertyName = "ShipBDt", NullValueHandling = NullValueHandling.Ignore)]
		public string ShippingBillDate { get; set; }

		[JsonProperty(PropertyName = "Port", NullValueHandling = NullValueHandling.Ignore)]
		public string PortCode { get; set; }

		[JsonProperty(PropertyName = "RefClm", NullValueHandling = NullValueHandling.Ignore)]
		public string ClaimRefund { get; set; }

		[JsonProperty(PropertyName = "ForCur")]
		public string CurrencyCode { get; set; }

		[JsonProperty(PropertyName = "CntCode")]
		public string CountryCode { get; set; }

		[JsonProperty(PropertyName = "ExpDuty", NullValueHandling = NullValueHandling.Ignore)]
		public decimal? ExportDuty { get; set; }
	}


	public class JEwbInfo
	{
		[JsonProperty(PropertyName = "Irn", NullValueHandling = NullValueHandling.Ignore)]
		public string Irn { get; set; }

		[JsonProperty(PropertyName = "TransId", NullValueHandling = NullValueHandling.Ignore)]
		public string TransporterId { get; set; }

		[JsonProperty(PropertyName = "TransName", NullValueHandling = NullValueHandling.Ignore)]
		public string TransporterName { get; set; }

		[JsonProperty(PropertyName = "TransMode", NullValueHandling = NullValueHandling.Ignore)]
		public string TransportMode { get; set; }

		[JsonProperty(PropertyName = "Distance", NullValueHandling = NullValueHandling.Ignore)]
		public int? Distance { get; set; }

		[JsonProperty(PropertyName = "TransDocNo", NullValueHandling = NullValueHandling.Ignore)]
		public string TransportDocNo { get; set; }

		[JsonProperty(PropertyName = "TransDocDt", NullValueHandling = NullValueHandling.Ignore)]
		public string TransportDocDate { get; set; }

		[JsonProperty(PropertyName = "VehNo", NullValueHandling = NullValueHandling.Ignore)]
		public string VehicleNo { get; set; }

		[JsonProperty(PropertyName = "VehType", NullValueHandling = NullValueHandling.Ignore)]//Keep Default as "R"
		public string VehicleType { get; set; }

		[JsonProperty(PropertyName = "ExpShipDtls", NullValueHandling = NullValueHandling.Ignore)]
		public JContactInfo ExportShipTo { get; set; }

		[JsonProperty(PropertyName = "DispDtls", NullValueHandling = NullValueHandling.Ignore)]
		public JContactInfo ShipFrom { get; set; }
	}

	public class JDocument
	{
		[JsonProperty(PropertyName = "AckNo", NullValueHandling = NullValueHandling.Ignore, Order = 1)]
		public long? AckNo { get; set; }

		[JsonProperty(PropertyName = "AckDt", NullValueHandling = NullValueHandling.Ignore, Order = 2)]
		public string AckDate { get; set; }

		[JsonProperty(PropertyName = "Version", NullValueHandling = NullValueHandling.Ignore, Order = 3)]
		public string Version { get; set; }

		[JsonProperty(PropertyName = "Irn", NullValueHandling = NullValueHandling.Ignore, Order = 4)]
		public string Irn { get; set; }

		[JsonProperty(PropertyName = "TranDtls", NullValueHandling = NullValueHandling.Ignore, Order = 5)]
		public JTxnInfo TxnInfo { get; set; }

		[JsonProperty(PropertyName = "DocDtls", NullValueHandling = NullValueHandling.Ignore, Order = 6)]
		public JDocInfo DocInfo { get; set; }

		[JsonProperty(PropertyName = "SellerDtls", NullValueHandling = NullValueHandling.Ignore, Order = 7)]
		public JContactInfo Seller { get; set; }

		[JsonProperty(PropertyName = "BuyerDtls", NullValueHandling = NullValueHandling.Ignore, Order = 8)]
		public JContactInfo Buyer { get; set; }

		[JsonProperty(PropertyName = "DispDtls", NullValueHandling = NullValueHandling.Ignore, Order = 9)]
		public JContactInfo ShipFrom;

		[JsonProperty(PropertyName = "ShipDtls", NullValueHandling = NullValueHandling.Ignore, Order = 10)]
		public JContactInfo ShipTo { get; set; }

		[JsonProperty(PropertyName = "ItemList", NullValueHandling = NullValueHandling.Ignore, Order = 11)]
		public List<JLineItem> Items { get; set; }

		[JsonProperty(PropertyName = "ValDtls", NullValueHandling = NullValueHandling.Ignore, Order = 12)]
		public JDocSummary DocSummary { get; set; }

		[JsonProperty(PropertyName = "PayDtls", NullValueHandling = NullValueHandling.Ignore, Order = 13)]
		public JPaymentInfo PaymentInfo { get; set; }

		[JsonProperty(PropertyName = "RefDtls", NullValueHandling = NullValueHandling.Ignore, Order = 14)]
		public JReferenceInfo ReferenceInfo { get; set; }

		[JsonProperty(PropertyName = "AddlDocDtls", NullValueHandling = NullValueHandling.Ignore, Order = 15)]
		public List<JSupportingDoc> SupportingDocs { get; set; }

		[JsonProperty(PropertyName = "ExpDtls", NullValueHandling = NullValueHandling.Ignore, Order = 16)]
		public JExportInfo ExportInfo { get; set; }

		[JsonProperty(PropertyName = "EwbDtls", NullValueHandling = NullValueHandling.Ignore, Order = 17)]
		public JEwbInfo EwbInfo { get; set; }

        [JsonProperty(PropertyName = "Inv_Info", NullValueHandling = NullValueHandling.Ignore, Order = 17)]
        public JPrecedingDoc Inv_Info { get; set; }
    }

	public class JCancelRequest
	{
		[JsonProperty(PropertyName = "Irn")]
		public string Irn { get; set; }

		[JsonProperty(PropertyName = "CnlRsn")]
		public string ReasonCode { get; set; }

		[JsonProperty(PropertyName = "CnlRem", NullValueHandling = NullValueHandling.Ignore)]
		public string Remarks { get; set; }
	}

    
	public class JEwbIrnResponse
	{
		[JsonProperty(PropertyName = "EwbNo", NullValueHandling = NullValueHandling.Ignore)]
		public long EwbNo { get; set; }

		[JsonProperty(PropertyName = "EwbDt", NullValueHandling = NullValueHandling.Ignore)]
		public string EwbDate { get; set; }

		[JsonProperty(PropertyName = "EwbValidTill", NullValueHandling = NullValueHandling.Ignore)]
		public string EwbValidityTime { get; set; }

		[JsonProperty(PropertyName = "Status", NullValueHandling = NullValueHandling.Ignore)]
		public string Status { get; set; }

		[JsonProperty(PropertyName = "Remarks", NullValueHandling = NullValueHandling.Ignore)]
		public string Remarks { get; set; }
	}


	public class JCancelEwbRequest
	{
		[JsonProperty(PropertyName = "ewbNo")]
		public string EwbNo { get; set; }

		[JsonProperty(PropertyName = "cancelRsnCode")]
		public string ReasonCode { get; set; }

		[JsonProperty(PropertyName = "cancelRmrk", NullValueHandling = NullValueHandling.Ignore)]
		public string Remarks { get; set; }
	}


}