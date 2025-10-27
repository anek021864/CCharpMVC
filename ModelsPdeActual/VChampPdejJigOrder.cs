using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class VChampPdejJigOrder
{
    public string? RequisitionNumberFiller { get; set; }

    public string? PoNumberFiller { get; set; }

    public string? Comments { get; set; }

    public string? SituationCode { get; set; }

    public string? Situation { get; set; }

    public string? ItemCode { get; set; }

    public string? CategoryCode { get; set; }

    public string? ItemDescription { get; set; }

    public string BuyerUserCode { get; set; } = null!;

    public decimal RequestQuantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string? LocationCode { get; set; }

    public string? Kanjo { get; set; }

    public string? Himoku { get; set; }

    public string? Tousei { get; set; }

    public string? UomCode { get; set; }

    public string? VendorCode { get; set; }

    public string? VendorName { get; set; }

    public string? CountryOfOriginCode { get; set; }

    public string? RequesterSectionCode { get; set; }

    public string? RequesterInfo { get; set; }

    public string? RequesterMail { get; set; }

    public DateTime? ReqCreationDate { get; set; }

    public string? AuthorizerInfo { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? AuthorizationNote { get; set; }

    public DateTime? OrderedDate { get; set; }

    public string? OrderNumber { get; set; }

    public string? BudgetCodeFiller { get; set; }

    public string? AssetsCode { get; set; }

    public string? UseLocationName { get; set; }

    public string? ReceiptLocationName { get; set; }

    public string? PrintClassFiller { get; set; }

    public string? DocumentsContents { get; set; }

    public string? AttachmentClass { get; set; }

    public DateTime? NeedByDate { get; set; }

    public DateTime? PromisedDate { get; set; }

    public string? ManufacturerCodeFiller { get; set; }

    public string? Model { get; set; }

    public string? UseLocationCode { get; set; }

    public string? CurrencyCode { get; set; }

    public string? TermsId { get; set; }

    public string? TaxRateCode { get; set; }

    public string? TaxPer { get; set; }

    public string? WaybillNo { get; set; }

    public string? InvoiceNo { get; set; }

    public string? ChargeClass { get; set; }

    public string? TradeTerms { get; set; }

    public string? TradePoint { get; set; }

    public string? FreightTermsLookupCode { get; set; }

    public string? InvoiceDate { get; set; }

    public string? WaybillDate { get; set; }

    public string? DeliverySlipNumber { get; set; }

    public string? BillNumber { get; set; }

    public string? InsuranceFee { get; set; }

    public string? FreightFee { get; set; }

    public string? CustomsClearanceFee { get; set; }

    public string? DomesticDeliveryFee { get; set; }

    public string? OtherExpenses { get; set; }

    public string? PriceNotax { get; set; }

    public string? PriceIntax { get; set; }

    public string? InspectionClass { get; set; }

    public string? InspectionLocation { get; set; }

    public decimal ExpextedPrice { get; set; }

    public decimal QuantityOrdered { get; set; }

    public decimal QuantityInvoice { get; set; }

    public string? CompleteFlag { get; set; }

    public string? DelayNote { get; set; }

    public string? ManufacturerName { get; set; }

    public string? ContactCode { get; set; }

    public decimal QuantityReceived { get; set; }

    public decimal QuantityAccepted { get; set; }

    public decimal QuantityRejected { get; set; }

    public DateTime? CancelDate { get; set; }

    public DateTime? PoLastUpdateDate { get; set; }

    public string? TemporaryPriceClass { get; set; }

    public decimal TemporaryPrice { get; set; }

    public string? CancelRequisitionNumber { get; set; }

    public decimal BaseUnitPrice { get; set; }

    public string? SendClass { get; set; }

    public string? ReqUomCode { get; set; }

    public byte ReceiveCloseTolerance { get; set; }

    public string? RequesterCorporationCode { get; set; }

    public string? BuyerCorporationCode { get; set; }

    public string? ReceiverCorporationCode { get; set; }

    public string? AcceptCorporationCode { get; set; }

    public string? AuctionNumber { get; set; }

    public string? PromoNumber { get; set; }

    public string? CimsNumber { get; set; }

    public string? UnspscCode { get; set; }

    public string? ThemeId { get; set; }

    public string? PoReqLocationCode { get; set; }

    public string? PoReqKanjo { get; set; }

    public string? PoReqHimoku { get; set; }

    public string? PoReqTousei { get; set; }

    public string? PoReqOrderNumber { get; set; }

    public string? PoReqAccetCode { get; set; }

    public string? PoReqBudgetCode { get; set; }

    public string? PoReqAssetsSecCode { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public string? LastUpdatedBy { get; set; }

    public DateTime? LastUpdateDate { get; set; }

    public string? LastUpdateLogin { get; set; }

    public string? RequestId { get; set; }

    public string? ProgramApplicationId { get; set; }

    public string? ProgramId { get; set; }

    public DateTime? ProgramUpdateDate { get; set; }
}
