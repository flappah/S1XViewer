using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class Terminal : Layout, ITerminal, IS131Feature
    {
        public string PortFacilityNumber { get; set; } = string.Empty;
        public string CategoryOfHarbourFacility { get; set; } = string.Empty;
        public string CategoryOfTerminal { get; set; } = string.Empty;
        public string[] CategoryOfCargo { get; set; } = new string[0];
        public string[] Product { get; set; } = new string[0];
        public string TerminalIdentifier { get; set; } = string.Empty;
        public string SMDGTerminalCode { get; set; } = string.Empty;
        public string UNLocationCode { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new Terminal()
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
                PortFacilityNumber = PortFacilityNumber,
                CategoryOfHarbourFacility = CategoryOfHarbourFacility,
                CategoryOfTerminal = CategoryOfTerminal,
                CategoryOfCargo = CategoryOfCargo == null ? new string[0] : Array.ConvertAll(CategoryOfCargo, s => s),
                Product = Product == null ? new string[0] : Array.ConvertAll(Product, s => s),
                TerminalIdentifier = TerminalIdentifier,
                SMDGTerminalCode = SMDGTerminalCode,
                UNLocationCode = UNLocationCode,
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
        /// <param name="nameSpacePrefix"></param>
        /// <returns></returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var portFacilityNumberNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}portFacilityNumber", mgr);
            if (portFacilityNumberNode != null && portFacilityNumberNode.HasChildNodes)
            {
                PortFacilityNumber = portFacilityNumberNode.FirstChild?.InnerText ?? string.Empty;
            }

            var categoryOfHarbourFacilityNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfHarbourFacility", mgr);
            if (categoryOfHarbourFacilityNode != null && categoryOfHarbourFacilityNode.HasChildNodes)
            {
                CategoryOfHarbourFacility = categoryOfHarbourFacilityNode.FirstChild?.InnerText ?? string.Empty;
            }

            var categoryOfTerminalNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfTerminal", mgr);
            if (categoryOfTerminalNode != null && categoryOfTerminalNode.HasChildNodes)
            {
                CategoryOfTerminal = categoryOfTerminalNode.FirstChild?.InnerText ?? string.Empty;
            }

            var categoryOfCargoNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfCargo", mgr);
            if (categoryOfCargoNodes != null && categoryOfCargoNodes.Count > 0)
            {
                var categoryOfCargos = new List<string>();
                foreach (XmlNode categoryOfCargoNode in categoryOfCargoNodes)
                {
                    if (categoryOfCargoNode != null && 
                        categoryOfCargoNode.HasChildNodes && 
                        !String.IsNullOrEmpty(categoryOfCargoNode.FirstChild?.InnerText ?? ""))
                    {
                        categoryOfCargos.Add(categoryOfCargoNode.FirstChild?.InnerText ?? "");
                    }
                }

                categoryOfCargos.Sort();
                CategoryOfCargo = categoryOfCargos.ToArray();
            }

            var productNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}product", mgr);
            if (productNodes != null && productNodes.Count > 0)
            {
                var products = new List<string>();
                foreach (XmlNode productNode in productNodes)
                {
                    if (productNode != null && 
                        productNode.HasChildNodes && 
                        !String.IsNullOrEmpty(productNode.FirstChild?.InnerText ?? ""))
                    {
                        products.Add(productNode.FirstChild?.InnerText ?? "");
                    }
                }

                products.Sort();
                Product = products.ToArray();
            }

            var terminalIdentifierNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}terminalIdentifier", mgr);
            if (terminalIdentifierNode != null && terminalIdentifierNode.HasChildNodes)
            {
                TerminalIdentifier = terminalIdentifierNode.FirstChild?.InnerText ?? string.Empty;
            }

            var sMDGTerminalCodeNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sMDGTerminalCode", mgr);
            if (sMDGTerminalCodeNode != null && sMDGTerminalCodeNode.HasChildNodes)
            {
                SMDGTerminalCode = sMDGTerminalCodeNode.FirstChild?.InnerText ?? string.Empty;
            }

            var uNLocationCodeNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}uNLocationCode", mgr);
            if (uNLocationCodeNode != null && uNLocationCodeNode.HasChildNodes)
            {
                UNLocationCode = uNLocationCodeNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "TERMNL01";

            var productAttribute = Product.ToList();

            if (productAttribute.Count == 1 &&
                (productAttribute.Count(q => q.Trim().Equals("1")) > 0 ||
                 productAttribute.Count(q => q.Trim().Equals("7")) > 0 ||
                 productAttribute.Count(q => q.Trim().Equals("18")) > 0 ||
                 productAttribute.Count(q => q.Trim().Equals("19")) > 0))
            {
                switch (productAttribute[0])
                {
                    case "1":
                        return "TRMOIL91";

                    case "7":
                        return "TRMCHE91";

                    case "18":
                        return "TRMLNG91";

                    case "19":
                        return "TRMLPG91";

                    default:
                        return "TRMGEN91";
                }
            }
            else if (!String.IsNullOrWhiteSpace(CategoryOfHarbourFacility?.Trim()))
            {
                switch(CategoryOfHarbourFacility.Trim())
                {
                    case "1":
                        return "ROLROL01";

                    case "3":
                        return "TERMNL92";

                    case "5":
                        return "SMCFAC02";

                    case "7":
                        return "TRMTNK91";

                    case "8":
                        return "TERMNL93";

                    case "10":
                        return "TRMCON91";

                    case "11":
                        return "TERMNL94";

                    default:
                        return "TRMGEN91";
                }
            }
            else
            {
                return "TRMGEN91";
            }
        }
    }
}
