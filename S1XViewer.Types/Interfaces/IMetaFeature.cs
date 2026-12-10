using Esri.ArcGISRuntime.Geometry;

namespace S1XViewer.Types.Interfaces
{
    public interface IMetaFeature : IFeature
    {
        string[] InteroperabilityIdentifier { get; set; }
        Geometry? Geometry { get; set; }
    }
}
