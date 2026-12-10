using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;

namespace S1XViewer.Types.Interfaces
{
    public interface IGeoFeature : IFeature
    {
         IFeatureName[] FeatureName { get; set; } 
         IDateRange FixedDateRange { get; set; }
         IDateRange[] PeriodicDateRange { get; set; } 
         ISourceIndication[] SourceIndication { get; set; }
         ITextContent[] TextContent { get; set; }

        // v2.0 attributes
         IRxnCode[] RxnCode { get; set; }
         IGraphic[] Graphic { get; set; }
        string ScaleMinimum { get; set; } 
         string Source { get; set; }
         string SourceType { get; set; } 
         DateTime ReportedDate { get; set; } 
         string LocationMaritimeResourceName { get; set; } 
         string GlobalLocationNumber { get; set; } 
         string[] InteroperabilityIdentifier { get; set; }

        Esri.ArcGISRuntime.Geometry.Geometry? Geometry { get; set; }

        string GetSymbolName(string nameSpacePrefix = "");

        (string type, Feature? feature, Esri.ArcGISRuntime.UI.Graphic? graphic) Render(IFeatureRendererManager featureRendererManager, SpatialReference? horizontalCRS, S1xxTypes s100Type = S1xxTypes.Null);
    }
}