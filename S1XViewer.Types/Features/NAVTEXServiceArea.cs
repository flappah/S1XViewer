using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;

namespace S1XViewer.Types.Features
{
    public class NAVTEXServiceArea : GeoFeatureBase, IS123Feature, INAVTEXServiceArea
    {
        public string TypeOfNAVTEXService { get; set; } = string.Empty;
        public string IdNAVAREA { get; set; } = string.Empty;
        public string TransmitterIdentificationCharacter { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new NAVTEXServiceArea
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
                Geometry = Geometry,
                TypeOfNAVTEXService = TypeOfNAVTEXService,
                IdNAVAREA = IdNAVAREA,
                TransmitterIdentificationCharacter = TransmitterIdentificationCharacter,
                Nationality = Nationality,
                Status = Status,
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

            var typeOfNAVTEXServiceNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}typeOfNAVTEXService", mgr);
            if (typeOfNAVTEXServiceNode != null && typeOfNAVTEXServiceNode.HasChildNodes)
            {
                TypeOfNAVTEXService = typeOfNAVTEXServiceNode.FirstChild?.InnerText ?? string.Empty;
            }

            var idNAVAREANode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}idNAVAREA", mgr);
            if (idNAVAREANode != null && idNAVAREANode.HasChildNodes)
            {
                IdNAVAREA = idNAVAREANode.FirstChild?.InnerText ?? string.Empty;
            }

            var transmitterIdentCharNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}transmitterIdentificationCharacter", mgr);
            if (transmitterIdentCharNode != null && transmitterIdentCharNode.HasChildNodes)
            {
                TransmitterIdentificationCharacter = transmitterIdentCharNode.FirstChild?.InnerText ?? string.Empty;
            }

            var nationalityNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}nationality", mgr);
            if (nationalityNode != null && nationalityNode.HasChildNodes)
            {
                Nationality = nationalityNode.FirstChild?.InnerText ?? string.Empty;
            }

            var statusNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}status", mgr);
            if (statusNode != null && statusNode.HasChildNodes)
            {
                Status = statusNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "NVTXSRVARE";
        }
    }
}
