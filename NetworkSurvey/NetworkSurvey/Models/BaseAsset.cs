using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkSurvey.Models
{
 
    public class BaseAsset
    {
        public string? Name { get; set; }
        public string? SubType { get; set; }
        public int? FeederCode { get; set; }
        public string? FeederName { get; set; }
        public string? Phase { get; set; }
        public string? Town { get; set; }
        public int? SectionCode { get; set; }
        public string? Panchayath { get; set; }
        public string? Village { get; set; }
        public DateTime? SurveyDate { get; set; }
        public string? SurveyedBy { get; set; }
        public string? SurveyorRemarks { get; set; }
        public string? ImageUrl { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [NotMapped]
        public string? ImageBase64 { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    #region Busbar
    public class Busbar : BaseAsset
    {
        public int BusbarId { get; set; }
        public string? BusbarInstallLocation { get; set; }
        public string? VoltageKV { get; set; } 
        public short? RatedAmps { get; set; }
        public short? BusbarType { get; set; }
        public string? BusbarShape { get; set; }
        public string? ConductorMaterial { get; set; }
        public string? TracingStatus { get; set; }
        public double? ShapeLength { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
    }
    #endregion

    #region CableJoint
    public class CableJoint : BaseAsset
    {
        public int CableJointID { get; set; }
        public string? VoltageKV { get; set; } 
        public string? LocationName { get; set; }
        public string? Class { get; set; }
        public string? Type { get; set; }
    }
    #endregion

    #region ChargingStation
    public class ChargingStation : BaseAsset
    {
        public int ChargingStationID { get; set; }
        public string? VoltageKV { get; set; } 
        public string? Location { get; set; }
        public string? SupplyVoltage { get; set; }
        public string? CapacityKVA { get; set; }
        public string? Ownership { get; set; }
        public string? ConsumerNumber { get; set; }
        public string? TransformerCode { get; set; }
    }
    #endregion

    #region CTPTUnit
    public class CTPTUnit : BaseAsset
    {
        public int CTPTUnitID { get; set; }
        public string? BorderMeterName { get; set; }
        public string? Make { get; set; }
        public string? Type { get; set; }
        public string? CTRatio { get; set; }
        public string? PTRatio { get; set; }
        public string? PoleCode { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? DateCreated { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? DateModified { get; set; }
    }
    #endregion

    #region DistributionTransformer
    public class DistributionTransformer : BaseAsset
    {
        public int DistributionTransformerID { get; set; }
        public string? DTRCode { get; set; }
        public string? VoltageKV { get; set; } 
        public string? CapacityKVA { get; set; }
        public string? HighVoltageSideVolts { get; set; }
        public bool? CompletelySelfProtected { get; set; }
        public string? InsulationType { get; set; }
        public string? Cooling { get; set; }
        public string? HTProtection { get; set; }
        public bool? LightningProtection { get; set; }
        public string? LTProtection { get; set; }
        public string? LowSideVoltage { get; set; }
        public string? TransformerMounting { get; set; }
        public string? VectorGroup { get; set; }
        public string? CustomerClassCode { get; set; }
        public string? StarRating { get; set; }
        public string? Ownership { get; set; }
        public string? Make { get; set; }
        public string? SerialNumber { get; set; }
        public string? HTConsumerNumber { get; set; }
        public string? Metering { get; set; }
        public int? NumberOfCircuits { get; set; }
    }
    #endregion

    #region FaultPassageIndicator
    public class FaultPassageIndicator : BaseAsset
    {
        public int FPIID { get; set; }
        public string? InstalledLocation { get; set; }
        public bool? Directional { get; set; }
        public string? VoltageKV { get; set; } 
        public string? IndicatorType { get; set; }
        public string? NormalRatedCurrent { get; set; }
        public string? CurrentLimit { get; set; }
        public bool? Communicable { get; set; }
        public bool? RemoteResettable { get; set; }
        public string? Make { get; set; }
        public string? SerialNumber { get; set; } 
    }
    #endregion

    #region Fuse
    public class Fuse : BaseAsset
    {
        public int FuseID { get; set; }
        public string? InstalledLocation { get; set; }
        public string? LocationName { get; set; }
        public string? VoltageKV { get; set; } 
        public string? PoleCode { get; set; }
        public string? DTRCode { get; set; }
        public string? DTRName { get; set; }
        public string? PresentPosition { get; set; }
        public string? Purpose { get; set; }
    }
    #endregion

    #region GenerationPoint
    public class GenerationPoint : BaseAsset
    {
        public int GenerationPointID { get; set; }
        public string? Type { get; set; }
        public string? VoltageKV { get; set; } 

        public string? ConsumerNumber { get; set; }
        public string? DTRCode { get; set; }
        public string? GenerationType { get; set; }
        public string? InjectionPoleCode { get; set; }
    }
    #endregion

    #region HTCable
    public class HTCable : BaseAsset
    {
        public int HTCableID { get; set; }
        public string? Laying { get; set; }
        public string? VoltageKV { get; set; } 
        public int? NumberOfCores { get; set; }
        public string? InsulationType { get; set; }
        public string? TracingStatus { get; set; }
        public string? ConductorMaterial { get; set; }
        public string? NumberOfCircuits { get; set; }
        public string? CableSize { get; set; }
        public bool? IsActive { get; set; }
        public bool? Armoured { get; set; }
        public int? RatedCurrent { get; set; }
        public string? CableType { get; set; }
        public int? WorkOrderID { get; set; }
        public double? ShapeLength { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
    }
    #endregion

    #region HTLine
    public class HTLine : BaseAsset
    {
        public int HTLineID { get; set; }
        public int? PreviousPoleCode { get; set; }
        public int? NextPoleCode { get; set; }
        public string? VoltageKV { get; set; } 
        public string? TracingStatus { get; set; }
        public string? TypeOfSupport { get; set; }
        public string? Configuration { get; set; }
        public string? ConductorMaterial { get; set; }
        public string? ConductorCovering { get; set; }
        public string? ConductorType { get; set; }
        public string? ConductorSize { get; set; }
        public bool? IsABC { get; set; }
        public int? RatedCurrent { get; set; }
        public string? OverheadHeight { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
    }
    #endregion

    #region LightningArrestor
    public class LightningArrestor : BaseAsset
    {
        public int LightningArrestorID { get; set; }
        public string? InstalledLocation { get; set; }
        public string? VoltageKV { get; set; }
        public string? LocationName { get; set; }
        public string? DTRCode { get; set; }
        public string? DTRName { get; set; }
        public string? Make { get; set; }
        public string? Type { get; set; }
        public string? DischargeCurrent { get; set; }
    }
    #endregion

    #region LTCable
    public class LTCable : BaseAsset
    {
        public int LTCableID { get; set; }
        public string? VoltageKV { get; set; } 
        public int? DTRCode { get; set; }
        public string? CircuitName { get; set; }
        public int? NumberOfCore { get; set; }
        public string? InsulationType { get; set; }
        public string? ConductorMaterial { get; set; }
        public string? NumberOfCircuits { get; set; }
        public string? CableSize { get; set; }
        public bool? Armoured { get; set; }
        public int? RatedCurrent { get; set; }
        public bool? TracingStatus { get; set; }
        public string? CableType { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
    }
    #endregion

    #region LTLine
    public class LTLine : BaseAsset
    {
        public int LTLineID { get; set; }
        public string? DTRCode { get; set; }
        public string? VoltageKV { get; set; } 
        public string? DTRName { get; set; }
        public string? CircuitName { get; set; }
        public int? PreviousPoleCode { get; set; }
        public int? NextPoleCode { get; set; }
        public int? NumberOfWires { get; set; }
        public bool? TracingStatus { get; set; }
        public string? TypeOfSupport { get; set; }
        public string? Configuration { get; set; }
        public string? ConductorMaterial { get; set; }
        public string? ConductorType { get; set; }
        public string? ConductorSize { get; set; }
        public int? RatedCurrent { get; set; }
        public string? Impedance { get; set; }
        public string? Resistance { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
    }
    #endregion

    #region Meter
    public class Meter : BaseAsset
    {
        public int MeterID { get; set; }
        public string? MeterInstallLocation { get; set; }
        public string? VoltageKV { get; set; } 
        public string? LocationName { get; set; }
        public string? FromDivision { get; set; }
        public string? ToDivision { get; set; }
        public string? MeterCategory { get; set; }
        public string? Type { get; set; }
        public string? SerialNumber { get; set; }
        public string? Make { get; set; }
        public string? CTRatio { get; set; }
        public string? PTRatio { get; set; }
        public string? DialFactor { get; set; }
        public string? MeterProtocol { get; set; }
        public string? CommunicationProtocol { get; set; }
        public string? Port { get; set; }
        public string? DTRCode { get; set; }
        public int? WorkOrderID { get; set; }
    }
    #endregion

    #region Pillar
    public class Pillar : BaseAsset
    {
        public int PillarID { get; set; }
        public string? Mounting { get; set; }
        public string? VoltageKV { get; set; } 
        public string? PoleCode { get; set; }
        public int? DTRCode { get; set; }
        public int? NoOfConnection { get; set; }
        public int? NumberOfCircuits { get; set; }
        public bool? UtilityOwnedPillar { get; set; }
        public string? Make { get; set; }
        public string? SerialNumber { get; set; }
    }
    #endregion

    #region RingMainUnit
    public class RingMainUnit : BaseAsset
    {
        public int RingMainUnitID { get; set; }
        public string? Voltage { get; set; }
        public string? RMULocationName { get; set; }
        public string? RMULocationCode { get; set; }
        public int? NumberOfRMUs { get; set; }
        public string? RMUUnitID { get; set; }
        public string? RMUSerialNumber { get; set; }
        public string? RMUType { get; set; }
        public int? DTRCode1 { get; set; }
        public int? DTRCode2 { get; set; }
        public int? DTRCode3 { get; set; }
        public int? DTRCode4 { get; set; }
        public int? DTRCode5 { get; set; }
        public string? NormalPositionC1_LBS { get; set; }
        public string? NormalPositionC2_LBS { get; set; }
        public string? NormalPositionC3_LBS { get; set; }
        public string? NormalPositionC4_LBS { get; set; }
        public string? NormalPositionC5_LBS { get; set; }
        public string? NormalPositionT1_Breaker { get; set; }
        public string? NormalPositionT2_Breaker { get; set; }
        public string? NormalPositionT3_Breaker { get; set; }
        public string? NormalPositionT4_Breaker { get; set; }
        public string? NormalPositionT5_Breaker { get; set; }
        public bool? IsFPI_C1 { get; set; }
        public bool? IsFPI_C2 { get; set; }
        public bool? IsFPI_C3 { get; set; }
        public bool? IsFPI_C4 { get; set; }
        public bool? IsFPI_C5 { get; set; }
        public string? Section { get; set; }
        public string? AssetCode { get; set; }
    }
    #endregion

    #region SupportStructure
    public class SupportStructure : BaseAsset
    {
        public int SupportStructureID { get; set; }
        public string? KSEB_Pole_Code { get; set; }
        public string? PoleStructure { get; set; }
        public bool? CutPoint { get; set; }
        public bool? Earthing { get; set; }
        public bool? GenerationInjection { get; set; }
        public bool? Interlink { get; set; }
        public int? FeederCode1 { get; set; }
        public int? FeederCode2 { get; set; }
        public int? DTRCode1 { get; set; }
        public int? DTRCode2 { get; set; }
        public int? DTRCode3 { get; set; }
        public int? DTRCode4 { get; set; }
        public double? PoleHeight { get; set; }
        public string? PoleType { get; set; }
        public bool? Streetlight { get; set; }
        public bool? StreetlightAutomaticController { get; set; }
        public bool? StreetlightSolarPowered { get; set; }
        public bool? PoleMountedEVCharger { get; set; }
    }
    #endregion

    #region SwitchAsset
    public class SwitchAsset : BaseAsset
    {
        public int SwitchAssetID { get; set; }
        public string? VoltageKV { get; set; } 
        public string? LocationName { get; set; }
        public string? PoleStructureCode { get; set; }
        public string? InstalledLocation { get; set; }
        public bool? Motorised { get; set; }
        public string? FromElement { get; set; }
        public string? ToElement { get; set; }
        public string? DefaultPosition { get; set; }
        public int? NormalRatedCurrent { get; set; }
        public string? Make { get; set; }
        public string? SerialNumber { get; set; }
    }
    #endregion

    #region CSS
    public class CSS : BaseAsset
    {
        public int CSSID { get; set; }
        public int? CSSCode { get; set; }
        public string? CapacityKVA { get; set; }
        public string? HighVoltageSideVolts { get; set; }
        public string? HTProtection { get; set; }
        public bool? LightningArrester { get; set; }
        public string? LTProtection { get; set; }
        public string? LowSideVoltage { get; set; }
        public string? VectorGroup { get; set; }
        public string? Shape { get; set; }
        public double? LocationCodeX { get; set; }
        public double? LocationCodeY { get; set; }
        public string? Coordinates { get; set; }
    }
    #endregion
}