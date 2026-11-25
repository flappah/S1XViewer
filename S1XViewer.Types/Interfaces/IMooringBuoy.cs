namespace S1XViewer.Types.Interfaces
{
    public interface IMooringBuoy : IHarbourPhysicalInfrastructure
    {
        float MaximumPermittedDraught { get; set; }
        float MaximumPermittedVesselLength { get; set; }
        float VesselLength { get; set; }
        bool VisitorsMooring { get; set; }
    }
}