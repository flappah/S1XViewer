using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;

namespace S1XViewer.Types.Features
{
    public class Bollard : HarbourPhysicalInfrastructure, IBollard, IS131Feature
    {
        public string Height { get; set; } = string.Empty;
        public string VerticalLength { get; set; } = string.Empty;

        // v2.0 attributes
        public string LocationMaritimeResourceName { get; set; } = string.Empty;
        public string InteroperabilityIdentifier { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new Bollard()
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
                    ? new SourceIndication()
                    : SourceIndication.DeepClone() as ISourceIndication,
                TextContent = TextContent == null
                    ? Array.Empty<TextContent>()
                    : Array.ConvertAll(TextContent, t => t.DeepClone() as ITextContent),
                LocationMaritimeResourceName = LocationMaritimeResourceName,
                GlobalLocationNumber = GlobalLocationNumber,
                InteroperabilityIdentifier = InteroperabilityIdentifier,
                Height = Height,
                VerticalLength = VerticalLength,
                Geometry = Geometry,
                Links = Links == null
                    ? Array.Empty<ILink>()
                    : Array.ConvertAll(Links, l => l.DeepClone() as ILink),
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="mgr"></param>
        /// <param name="nameSpacePrefix"></param>
        /// <returns></returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var locationMaritimeResourceNameNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}locationMaritimeResourceName", mgr);
            if (locationMaritimeResourceNameNode != null && locationMaritimeResourceNameNode.HasChildNodes)
            {
                LocationMaritimeResourceName = locationMaritimeResourceNameNode.FirstChild?.InnerText ?? "";
            }

            var globalLocationNumberNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}globalLocationNumber", mgr);
            if (globalLocationNumberNode != null && globalLocationNumberNode.HasChildNodes)
            {
                GlobalLocationNumber = globalLocationNumberNode.FirstChild?.InnerText ?? "";
            }

            var interoperabilityIdentifierNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}interoperabilityIdentifier", mgr);
            if (interoperabilityIdentifierNode != null && interoperabilityIdentifierNode.HasChildNodes)
            {
                InteroperabilityIdentifier = interoperabilityIdentifierNode.FirstChild?.InnerText ?? "";
            }

            var heightNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}height", mgr);
            if (heightNode != null && heightNode.HasChildNodes)
            {
                Height = heightNode.FirstChild?.InnerText ?? string.Empty;
            }

            var verticalLengthNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}verticalLength", mgr);
            if (verticalLengthNode != null && verticalLengthNode.HasChildNodes)
            {
                VerticalLength = verticalLengthNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName()
        {
            return "BLKADJ01";
        }
    }
}
