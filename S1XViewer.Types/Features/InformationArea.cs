using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;

namespace S1XViewer.Types.Features
{
    public class InformationArea : GeoFeatureBase, IS122Feature, IInformationArea
    {
        public string CategoryOfRelationShip { get; set; } = string.Empty;
        public string ActionOrActivity { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IFeature DeepClone()
        {
            return new InformationArea()
            {
                FeatureName = FeatureName == null
                    ? new[] { new FeatureName() }
                    : Array.ConvertAll(FeatureName, fn => fn.DeepClone() as IFeatureName),
                FixedDateRange = FixedDateRange == null
                    ? new DateRange()
                    : FixedDateRange.DeepClone() as IDateRange,
                Id = Id,
                PeriodicDateRange = PeriodicDateRange == null
                    ? Array.Empty<DateRange>()
                    : Array.ConvertAll(PeriodicDateRange, p => p.DeepClone() as IDateRange),
                SourceIndication = SourceIndication == null
                    ? Array.Empty<SourceIndication>()
                    : Array.ConvertAll(SourceIndication, p => p.DeepClone() as ISourceIndication),
                TextContent = TextContent == null
                    ? Array.Empty<TextContent>()
                    : Array.ConvertAll(TextContent, t => t.DeepClone() as ITextContent),
                RxnCode = RxnCode == null
                    ? Array.Empty<RxnCode>()
                    : Array.ConvertAll(RxnCode, fn => fn.DeepClone() as IRxnCode),
                Graphic = Graphic == null
                    ? new Graphic[0]
                    : Array.ConvertAll(Graphic, fn => fn.DeepClone() as IGraphic),
                ScaleMinimum = ScaleMinimum,
                Source = Source,
                SourceType = SourceType,
                ReportedDate = ReportedDate,
                LocationMaritimeResourceName = LocationMaritimeResourceName,
                GlobalLocationNumber = GlobalLocationNumber,
                InteroperabilityIdentifier = InteroperabilityIdentifier == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(InteroperabilityIdentifier, f => f),
                CategoryOfRelationShip = this.CategoryOfRelationShip,
                ActionOrActivity = this.ActionOrActivity,
                Geometry = Geometry,
                Links = Links == null
                    ? Array.Empty<Link>()
                    : Array.ConvertAll(Links, l => l.DeepClone() as ILink)
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="mgr"></param>
        /// <returns></returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var categoryOfRelationShipNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfRelationShip", mgr);
            if (categoryOfRelationShipNode != null && categoryOfRelationShipNode.HasChildNodes)
            {
                CategoryOfRelationShip = categoryOfRelationShipNode.FirstChild?.InnerText ?? string.Empty;
            }

            var actionOrActivityNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}actionOrActivity", mgr);
            if (actionOrActivityNode != null && actionOrActivityNode.HasChildNodes)
            {
                ActionOrActivity = actionOrActivityNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "MORFAC03";
        }
    }
}
