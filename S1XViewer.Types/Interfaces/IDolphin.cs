namespace S1XViewer.Types.Interfaces
{
    public interface IDolphin : IHarbourPhysicalInfrastructure
    {
        string[] CategoryOfDolphin { get; set; }

        // v2.0 attributes
        string LocationMaritimeResourceName { get; set; } 
        string GlobalLocationNumber { get; set; }
        string InteroperabilityIdentifier { get; set; }
    }
}
