using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class Dolphin : HarbourPhysicalInfrastructure, IDolphin, IS131Feature
    {
        public string[] CategoryOfDolphin { get; set; } = Array.Empty<string>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new Dolphin()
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
                CategoryOfDolphin = CategoryOfDolphin == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(CategoryOfDolphin, f => f),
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

            var categoryOfDolphinNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfDolphin", mgr);
            if (categoryOfDolphinNodes != null && categoryOfDolphinNodes.Count > 0)
            {
                var categories = new List<string>();
                foreach (XmlNode categoryOfDolphinNode in categoryOfDolphinNodes)
                {
                    if (categoryOfDolphinNode != null && categoryOfDolphinNode.HasChildNodes)
                    {
                        var categoryOfDolphin = categoryOfDolphinNode.FirstChild.InnerText;
                        categories.Add(categoryOfDolphin);
                    }
                }

                categories.Sort();
                CategoryOfDolphin = categories.ToArray();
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
            if (CategoryOfDolphin != null && CategoryOfDolphin.Length > 0)
            {
                if (CategoryOfDolphin.Length == 1)
                {
                    switch(CategoryOfDolphin[0].ToUpper())
                    {
                        case "MOORING DOLPHIN":
                            return "DLPHN03";

                        case "DEVIATION DOLPHIN":
                            return "DLPHN05";

                        case "BERTHING DOLPHIN":
                            return "DLPHN01";

                        case "FENDER OR BREASTING DOLPHIN":
                            return "DLPHN02";
                    }
                }
                else if (CategoryOfDolphin.Length == 2 && 
                        CategoryOfDolphin.Contains("MOORING DOLPHIN", StringComparer.OrdinalIgnoreCase) &&
                        CategoryOfDolphin.Contains("FENDER OR BREASTING DOLPHIN", StringComparer.OrdinalIgnoreCase))
                {
                    return "DLPHN04";
                }
            }

            return "DLPHN-01";
        }
    }
}
