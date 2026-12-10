using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Symbology;
using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using System.Globalization;
using System.IO;
using System.Xml;

namespace S1XViewer.Types
{
    public abstract class GeoFeatureBase : FeatureBase, IGeoFeature
    {
        public IFeatureName[] FeatureName { get; set; } = Array.Empty<FeatureName>();
        public IDateRange FixedDateRange { get; set; } = new DateRange();
        public IDateRange[] PeriodicDateRange { get; set; } = Array.Empty<DateRange>();
        public ISourceIndication[] SourceIndication { get; set; } = Array.Empty<SourceIndication>();
        public ITextContent[] TextContent { get; set; } = Array.Empty<TextContent>();

        // v2.0 attributes
        public IRxnCode[] RxnCode { get; set; } = Array.Empty<RxnCode>();
        public IGraphic[] Graphic { get; set; } = Array.Empty<Graphic>();
        public string ScaleMinimum { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string SourceType { get; set; } = string.Empty;
        public DateTime ReportedDate { get; set; } = DateTime.MinValue;
        public string LocationMaritimeResourceName { get; set; } = string.Empty;
        public string GlobalLocationNumber { get; set; } = string.Empty;
        public string[] InteroperabilityIdentifier { get; set; } = Array.Empty<string>();

        /// <summary>
        ///     Every geo-feature has a geometry, which can be a point, line or polygon. This property is used to store the geometry of the feature.
        /// </summary>
        public Esri.ArcGISRuntime.Geometry.Geometry? Geometry { get; set; }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>

        public abstract string GetSymbolName(string nameSpacePrefix = "");

        /// <summary>
        ///
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var featureNameNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}featureName", mgr);
            if (featureNameNodes != null && featureNameNodes.Count > 0)
            {
                var featureNames = new List<FeatureName>();
                foreach (XmlNode featureNameNode in featureNameNodes)
                {
                    var newFeatureName = new FeatureName();
                    newFeatureName.FromXml(featureNameNode, mgr, nameSpacePrefix);
                    featureNames.Add(newFeatureName);
                }
                FeatureName = featureNames.ToArray();
            }

            var fixedDateRangeNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}fixedDateRange", mgr);
            if (fixedDateRangeNode != null && fixedDateRangeNode.HasChildNodes)
            {
                FixedDateRange = new DateRange();
                FixedDateRange.FromXml(fixedDateRangeNode, mgr, nameSpacePrefix);
            }

            var periodicDateRangeNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}periodicDateRange", mgr);
            if (periodicDateRangeNodes != null && periodicDateRangeNodes.Count > 0)
            {
                var dateRanges = new List<DateRange>();
                foreach (XmlNode periodicDateRangeNode in periodicDateRangeNodes)
                {
                    var newDateRange = new DateRange();
                    newDateRange.FromXml(periodicDateRangeNode, mgr, nameSpacePrefix);
                    dateRanges.Add(newDateRange);
                }
                PeriodicDateRange = dateRanges.ToArray();
            }

            var sourceIndicationNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sourceIndication", mgr);
            if (sourceIndicationNodes != null && sourceIndicationNodes.Count > 0)
            {
                var sourceIndications = new List<SourceIndication>();
                foreach (XmlNode sourceIndicationNode in sourceIndicationNodes)
                {
                    var newSourceIndication = new SourceIndication();
                    newSourceIndication.FromXml(sourceIndicationNode, mgr, nameSpacePrefix);
                    sourceIndications.Add(newSourceIndication);
                }
                SourceIndication = sourceIndications.ToArray();
            }

            var textContentNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}textContent", mgr);
            if (textContentNodes != null && textContentNodes.Count > 0)
            {
                var textContentItems = new List<TextContent>();
                foreach (XmlNode textContentNode in textContentNodes)
                {
                    if (textContentNode != null && textContentNode.HasChildNodes)
                    {
                        var textContent = new ComplexTypes.TextContent();
                        textContent.FromXml(textContentNode, mgr, nameSpacePrefix);
                        textContentItems.Add(textContent);
                    }
                }
                TextContent = textContentItems.ToArray();
            }

            var locationMRNNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}locationMRN", mgr);
            if (locationMRNNode != null && locationMRNNode.HasChildNodes)
            {
                LocationMaritimeResourceName = locationMRNNode.FirstChild?.InnerText ?? string.Empty;
            }

            var globalLocationNumberNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}globalLocationNumber", mgr);
            if (globalLocationNumberNode != null && globalLocationNumberNode.HasChildNodes)
            {
                GlobalLocationNumber = globalLocationNumberNode.FirstChild?.InnerText ?? string.Empty;
            }

            var interoperabilityIdentifierNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}interoperabilityIdentifier", mgr);
            if (interoperabilityIdentifierNodes != null && interoperabilityIdentifierNodes.Count > 0)
            {
                var identifiers = new List<string>();
                foreach (XmlNode interoperabilityIdentifierNode in interoperabilityIdentifierNodes)
                {
                    if (interoperabilityIdentifierNode != null && 
                        interoperabilityIdentifierNode.HasChildNodes && 
                        !String.IsNullOrEmpty(interoperabilityIdentifierNode.FirstChild?.InnerText))
                    {
                        identifiers.Add(interoperabilityIdentifierNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }

                identifiers.Sort();
                InteroperabilityIdentifier = identifiers.ToArray();
            }

            var rxNCodeNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}rxNCode", mgr);
            if (rxNCodeNodes != null && rxNCodeNodes.Count > 0)
            {
                var rxnCodeItems = new List<RxnCode>();
                foreach (XmlNode rxnCodeNode in rxNCodeNodes)
                {
                    if (rxnCodeNode != null && rxnCodeNode.HasChildNodes)
                    {
                        var rxnCode = new ComplexTypes.RxnCode();
                        rxnCode.FromXml(rxnCodeNode, mgr, nameSpacePrefix);
                        rxnCodeItems.Add(rxnCode);
                    }
                }
                RxnCode = rxnCodeItems.ToArray();
            }

            var graphicNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}textContent", mgr);
            if (graphicNodes != null && graphicNodes.Count > 0)
            {
                var graphicItems = new List<Graphic>();
                foreach (XmlNode graphicNode in graphicNodes)
                {
                    if (graphicNode != null && graphicNode.HasChildNodes)
                    {
                        var graphic = new ComplexTypes.Graphic();
                        graphic.FromXml(graphicNode, mgr, nameSpacePrefix);
                        graphicItems.Add(graphic);
                    }
                }
                Graphic = graphicItems.ToArray();
            }

            var scaleMinimumNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}scaleMinimum", mgr);
            if (scaleMinimumNode != null && scaleMinimumNode.HasChildNodes)
            {
                ScaleMinimum = scaleMinimumNode.FirstChild?.InnerText ?? string.Empty;
            }

            var sourceNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}source", mgr);
            if (sourceNode != null && sourceNode.HasChildNodes)
            {
                Source = sourceNode.FirstChild?.InnerText ?? string.Empty;
            }

            var sourceTypeNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sourceType", mgr);
            if (sourceTypeNode != null && sourceTypeNode.HasChildNodes)
            {
                SourceType = sourceTypeNode.FirstChild?.InnerText ?? string.Empty;
            }

            var reportedDateNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}reportedDate", mgr);
            if (reportedDateNode != null && 
                reportedDateNode.HasChildNodes &&
                !String.IsNullOrEmpty(reportedDateNode.FirstChild?.InnerText ?? ""))
            {
                if (DateTime.TryParseExact(reportedDateNode.FirstChild?.InnerText ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime reportedDateValue))
                {
                    ReportedDate = reportedDateValue;
                }
                else if (DateTime.TryParseExact(reportedDateNode.FirstChild?.InnerText ?? "", "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out reportedDateValue))
                {
                    ReportedDate = reportedDateValue;
                }
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startPoint"></param>
        /// <param name="distance"></param>
        /// <param name="bearing"></param>
        /// <returns></returns>
        protected static (double Lat, double Lon) Destination((double Lat, double Lon) startPoint, double distance, double bearing)
        {
            var radius = 6378001;
            double lat1 = startPoint.Lat * (Math.PI / 180);
            double lon1 = startPoint.Lon * (Math.PI / 180);
            double brng = bearing * (Math.PI / 180);
            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(distance / radius) + Math.Cos(lat1) * Math.Sin(distance / radius) * Math.Cos(brng));
            double lon2 = lon1 + Math.Atan2(Math.Sin(brng) * Math.Sin(distance / radius) * Math.Cos(lat1), Math.Cos(distance / radius) - Math.Sin(lat1) * Math.Sin(lat2));
            return (lat2 * (180 / Math.PI), lon2 * (180 / Math.PI));
        }

        /// <summary>
        ///     Renders an ARCGIS feature
        /// </summary>
        /// <param name="featureRendererManager"></param>
        /// <param name="horizontalCRS"></param>
        /// <param name="s100Type"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public virtual (string type, Feature? feature, Esri.ArcGISRuntime.UI.Graphic? graphic) Render(IFeatureRendererManager featureRendererManager, SpatialReference? horizontalCRS, S1xxTypes s100Type = S1xxTypes.Null)
        {
            if (featureRendererManager is null)
            {
                throw new ArgumentNullException(nameof(featureRendererManager));
            }

            Field idField = new(FieldType.Text, "FeatureId", "Id", 50);
            Field nameField = new(FieldType.Text, "FeatureName", "Name", 255);

            if (Geometry is MapPoint mapPoint)
            {
                if (File.Exists(Path.Combine(AppContext.BaseDirectory, @$"images\{GetSymbolName(s100Type.ToString())}.png")))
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
                else
                {
                    FeatureCollectionTable? featureTable = featureRendererManager.Get("PointFeatures");
                    if (featureTable != null)
                    {
                        Esri.ArcGISRuntime.Data.Feature pointFeature = featureTable.CreateFeature();
                        pointFeature.SetAttributeValue(idField, Id);
                        pointFeature.SetAttributeValue(nameField, FeatureName.Length == 0 ? "" : FeatureName?[0]?.Name);
                        pointFeature.Geometry = Geometry;

                        return ("PointFeatures", pointFeature, null);
                    }
                }
            }
            else if (Geometry is Polyline)
            {
                FeatureCollectionTable? featureTable = featureRendererManager.Get("LineFeatures");
                if (featureTable != null)
                {
                    Esri.ArcGISRuntime.Data.Feature lineFeature = featureTable.CreateFeature();
                    lineFeature.SetAttributeValue(idField, Id);
                    lineFeature.SetAttributeValue(nameField, FeatureName.Length == 0 ? "" : FeatureName?[0]?.Name);
                    lineFeature.Geometry = Geometry;

                    return ("LineFeatures", lineFeature, null);
                }
            }
            else
            {
                FeatureCollectionTable? featureTable = featureRendererManager.Get("PolygonFeatures");
                if (featureTable != null)
                {
                    Esri.ArcGISRuntime.Data.Feature polyFeature = featureTable.CreateFeature();
                    polyFeature.SetAttributeValue(idField, Id);
                    polyFeature.SetAttributeValue(nameField, FeatureName.Length == 0 ? "" : FeatureName?[0]?.Name);
                    polyFeature.Geometry = Geometry;

                    var featureCode = GetSymbolName(s100Type.ToString());
                    if (!String.IsNullOrEmpty(featureCode) &&
                        File.Exists(Path.Combine(AppContext.BaseDirectory, @$"images\{featureCode}.png")) &&
                        Geometry is Polygon polygon)
                    {
                        var centerPointGeometry = GeometryEngine.LabelPoint(polygon);
                        var symbolUri = new Uri($"file:/{Path.Combine(AppContext.BaseDirectory, @$"images\{featureCode}.png")}");
                        var symbol = new PictureMarkerSymbol(symbolUri) { Width = 13, Height = 13 };
                        var graphic = new Esri.ArcGISRuntime.UI.Graphic
                        {
                            Geometry = centerPointGeometry,
                            Symbol = symbol
                        };
                        return ("PolygonFeatures", polyFeature, graphic);
                    }

                    return ("PolygonFeatures", polyFeature, null);
                }
            }

            return ("NoFeatures", null, null);
        }
    }
}
