namespace S1XViewer.Types.Interfaces
{
    public interface ICoverageIndication : IComplexType
    {
        string MinimumReceivedPower { get; set; }
        string MinimumSignalToInterferenceRatio { get; set; }
        string PresumedReceiverAntennaHeight { get; set; }
    }
}