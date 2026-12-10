namespace S1XViewer.Types.Interfaces
{
    public interface IConnectivitySubscriptionArea : IGeoFeature
    {
        string BaseStationAntennaHeight { get; set; }
        string CategoryOfConnectivitySubscription { get; set; }
        string CommunicationStandard { get; set; }
        ICoverageIndication? CoverageIndication { get; set; }
        string EstimatedRangeOfTransmission { get; set; }
        IFrequencyRange[] FrequencyRange { get; set; }
        ISectorLimits[] SectorLimit { get; set; }
    }
}