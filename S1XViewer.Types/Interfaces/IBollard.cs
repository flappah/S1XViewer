namespace S1XViewer.Types.Interfaces
{
    public interface IBollard : IHarbourPhysicalInfrastructure
    {
        string Height { get; set; } 
        string VerticalLength { get; set; }

        // v2.0 attributes
        string LocationMaritimeResourceName { get; set; } 
        string InteroperabilityIdentifier { get; set; }
    }
}
