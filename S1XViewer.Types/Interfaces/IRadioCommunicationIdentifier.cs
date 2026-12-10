namespace S1XViewer.Types.Interfaces
{
    public interface IRadioCommunicationIdentifier : IComplexType
    {
        string[] CallSign { get; set; }
        string[] CoastStationIdentifier { get; set; }
        string[] MMSICode { get; set; }
        string[] SelectiveCallNumber { get; set; }
    }
}