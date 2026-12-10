using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Globalization;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class Bollard : HarbourPhysicalInfrastructure, IBollard, IS131Feature
    {
        public float Height { get; set; } = 0.0f;
        public float VerticalLength { get; set; } = 0.0f;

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
                Height = Height,
                VerticalLength = VerticalLength,
                Geometry = Geometry,
                Links = Links == null
                    ? Array.Empty<ILink>()
                    : Array.ConvertAll(Links, l => l.DeepClone() as ILink)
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

            var heightNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}height", mgr);
            if (heightNode != null && 
                heightNode.HasChildNodes &&
                float.TryParse(heightNode.FirstChild?.InnerText, NumberStyles.Float, new CultureInfo("en-US"), out float heightValue))
            {
                Height = heightValue;
            }

            var verticalLengthNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}verticalLength", mgr);
            if (verticalLengthNode != null && 
                verticalLengthNode.HasChildNodes &&
                float.TryParse(verticalLengthNode.FirstChild?.InnerText, NumberStyles.Float, new CultureInfo("en-US"), out float verticalLengthValue))
            {
                VerticalLength = verticalLengthValue;
            }

            //var linkNodes = node.FirstChild?.SelectNodes("*[boolean(@xlink:href)]", mgr);
            //if (linkNodes != null && linkNodes.Count > 0)
            //{
            //    var links = new List<Link>();
            //    foreach (XmlNode linkNode in linkNodes)
            //    {
            //        var newLink = new Link();
            //        newLink.FromXml(linkNode, mgr);
            //        links.Add(newLink);
            //    }

            //    Links = links.ToArray();
            //}

            return this;
        }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "BOLDR01";
        }
    }
}
