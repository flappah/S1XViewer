using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Symbology;
using S1XViewer.Types.Interfaces;
using System.IO;

namespace S1XViewer.Types.Features
{
    public abstract class Layout : SupervisedArea, ILayout, IS131Feature
    {
        /// <summary>
        ///     Renders an ARCGIS feature
        /// </summary>
        /// <param name="featureRendererManager"></param>
        /// <param name="horizontalCRS"></param>
        /// <param name="s100Type"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public override (string type, Feature? feature, Esri.ArcGISRuntime.UI.Graphic? graphic) Render(IFeatureRendererManager featureRendererManager, SpatialReference? horizontalCRS, S1xxTypes s100Type = S1xxTypes.Null)
        {
            if (featureRendererManager is null)
            {
                throw new ArgumentNullException(nameof(featureRendererManager));
            }

            Field idField = new(FieldType.Text, "FeatureId", "Id", 50);
            Field nameField = new(FieldType.Text, "FeatureName", "Name", 255);

            if (Geometry is MapPoint mapPoint)
            {
                if (mapPoint != null && File.Exists(Path.Combine(AppContext.BaseDirectory, @$"images\{GetSymbolName(s100Type.ToString())}.png")))
                {
                    var symbolUri = new Uri($"file:/{Path.Combine(AppContext.BaseDirectory, @$"images\{GetSymbolName(s100Type.ToString())}.png")}");
                    var symbol = new PictureMarkerSymbol(symbolUri) { Width = 13, Height = 13 };

                    var graphic = new Esri.ArcGISRuntime.UI.Graphic
                    {
                        Geometry = mapPoint,
                        Symbol = symbol
                    };

                    FeatureCollectionTable? featureTable = featureRendererManager.Get("VectorFeatures");
                    if (featureTable != null)
                    {
                        Feature pointFeature = featureTable.CreateFeature();
                        pointFeature.SetAttributeValue(idField, Id);
                        pointFeature.SetAttributeValue(nameField, FeatureName?[0]?.Name);
                        pointFeature.Geometry = Geometry;

                        return ("VectorFeatures", pointFeature, graphic);
                    }
                }
            }

            return base.Render(featureRendererManager, horizontalCRS, s100Type);
        }
    }
}

