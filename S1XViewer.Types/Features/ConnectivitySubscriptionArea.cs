using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class ConnectivitySubscriptionArea : GeoFeatureBase, IS123Feature, IConnectivitySubscriptionArea
    {
        public string CategoryOfConnectivitySubscription { get; set; } = string.Empty;
        public string CommunicationStandard { get; set; } = string.Empty;
        public string EstimatedRangeOfTransmission { get; set; } = string.Empty;
        public string BaseStationAntennaHeight { get; set; } = string.Empty;
        public IFrequencyRange[] FrequencyRange { get; set; } = Array.Empty<IFrequencyRange>();
        public ISectorLimits[] SectorLimit { get; set; } = Array.Empty<ISectorLimits>();
        public ICoverageIndication? CoverageIndication { get; set; } = null;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new ConnectivitySubscriptionArea
            {
                FeatureName = FeatureName == null
                     ? new[] { new FeatureName() }
                     : Array.ConvertAll(FeatureName, fn => fn.DeepClone() as IFeatureName),
                FixedDateRange = FixedDateRange == null
                     ? new DateRange()
                     : FixedDateRange.DeepClone() as IDateRange,
                Id = Id,
                PeriodicDateRange = PeriodicDateRange == null
                     ? new DateRange[0]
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
                CategoryOfConnectivitySubscription = CategoryOfConnectivitySubscription,
                CommunicationStandard = CommunicationStandard,
                EstimatedRangeOfTransmission = EstimatedRangeOfTransmission,
                BaseStationAntennaHeight = BaseStationAntennaHeight,
                FrequencyRange = FrequencyRange.Select(fr => (IFrequencyRange)fr.DeepClone()).ToArray(),
                SectorLimit = SectorLimit.Select(sl => (ISectorLimits)sl.DeepClone()).ToArray(),
                CoverageIndication = CoverageIndication != null ? (ICoverageIndication)CoverageIndication.DeepClone() : null,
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

            var categoryOfConnectivitySubscriptionNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfConnectivitySubscription", mgr);
            if (categoryOfConnectivitySubscriptionNode != null && categoryOfConnectivitySubscriptionNode.HasChildNodes)
            {
                CategoryOfConnectivitySubscription = categoryOfConnectivitySubscriptionNode.FirstChild?.InnerText ?? string.Empty;
            }

            var communicationStandardNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}communicationStandard", mgr);
            if (communicationStandardNode != null && communicationStandardNode.HasChildNodes)
            {
                CommunicationStandard = communicationStandardNode.FirstChild?.InnerText ?? string.Empty;
            }

            var estimatedRangeOfTransmissionNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}estimatedRangeOfTransmission", mgr);
            if (estimatedRangeOfTransmissionNode != null && estimatedRangeOfTransmissionNode.HasChildNodes)
            {
                EstimatedRangeOfTransmission = estimatedRangeOfTransmissionNode.FirstChild?.InnerText ?? string.Empty;
            }

            var baseStationAntennaHeightNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}baseStationAntennaHeight", mgr);
            if (baseStationAntennaHeightNode != null && baseStationAntennaHeightNode.HasChildNodes)
            {
                BaseStationAntennaHeight = baseStationAntennaHeightNode.FirstChild?.InnerText ?? string.Empty;
            }

            var frequencyRangeNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}frequencyRange", mgr);
            if (frequencyRangeNodes != null && frequencyRangeNodes.Count > 0)
            {
                var frequencyRanges = new List<FrequencyRange>();
                foreach (XmlNode frequencyRangeNode in frequencyRangeNodes)
                {
                    if (frequencyRangeNode != null && frequencyRangeNode.HasChildNodes)
                    {
                        var newFrequencyRange = new FrequencyRange();
                        newFrequencyRange.FromXml(frequencyRangeNode, mgr, nameSpacePrefix);
                        frequencyRanges.Add(newFrequencyRange);
                    }
                }
                FrequencyRange = frequencyRanges.ToArray();
            }

            var sectorLimitNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorLimit", mgr);
            if (sectorLimitNodes != null && sectorLimitNodes.Count > 0)
            {
                var sectorLimits = new List<SectorLimits>();
                foreach (XmlNode sectorLimitNode in sectorLimitNodes)
                {
                    if (sectorLimitNode != null && sectorLimitNode.HasChildNodes)
                    {
                        var newSectorLimit = new SectorLimits();
                        newSectorLimit.FromXml(sectorLimitNode, mgr, nameSpacePrefix);
                        sectorLimits.Add(newSectorLimit);
                    }
                }
                SectorLimit = sectorLimits.ToArray();
            }

            var coverageIndicationNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}coverageIndication", mgr);
            if (coverageIndicationNode != null && coverageIndicationNode.HasChildNodes)
            {
                CoverageIndication = new CoverageIndication();
                CoverageIndication.FromXml(coverageIndicationNode, mgr, nameSpacePrefix);
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameSpacePrefix"></param>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "";
        }
    }
}
