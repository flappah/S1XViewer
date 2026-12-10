using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class RadioStation : GeoFeatureBase, IRadioStation, IS123Feature
    {
        public string CategoryOfRadioStation { get; set; } = string.Empty;
        public string EstimatedRangeOffTransmission { get; set; } = string.Empty;
        public string TransmissionContent { get; set; } = string.Empty;
        public bool? RemoteControlled { get; set; } = null;
        public string Status { get; set; } = string.Empty;
        public IRadioCommunicationIdentifier[] RadioCommunicationIdentifiers { get; set; } = Array.Empty<RadioCommunicationIdentifier>();
        public ISectorLimits[] SectorLimit { get; set; } = Array.Empty<ISectorLimits>();
        public string HoursOfWatch { get; set; } = string.Empty;

        // older v1 attributes
        public string CallSign { get; set; } = string.Empty;
        public IOrientation Orientation { get; set; } = new Orientation();
        public IRadioStationCommunicationDescription[] RadioStationCommunicationDescription { get; set; } = Array.Empty<RadioStationCommunicationDescription>();

        /// <summary>
        ///     Deep clones the object
        /// </summary>
        /// <returns>IComplexType</returns>
        public override IFeature DeepClone()
        {
            return new RadioStation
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
                CallSign = CallSign,
                CategoryOfRadioStation = CategoryOfRadioStation,
                EstimatedRangeOffTransmission = EstimatedRangeOffTransmission,
                Orientation = Orientation == null
                    ? new Orientation()
                    : Orientation.DeepClone() as IOrientation,
                RadioStationCommunicationDescription = RadioStationCommunicationDescription == null
                    ? Array.Empty<RadioStationCommunicationDescription>()
                    : Array.ConvertAll(RadioStationCommunicationDescription, rcd => rcd.DeepClone() as IRadioStationCommunicationDescription),
                Status = Status,
                TransmissionContent = TransmissionContent,
                RemoteControlled = RemoteControlled,
                RadioCommunicationIdentifiers = RadioCommunicationIdentifiers == null
                    ? Array.Empty<RadioCommunicationIdentifier>()
                    : Array.ConvertAll(RadioCommunicationIdentifiers, rci => rci.DeepClone() as IRadioCommunicationIdentifier),
                SectorLimit = SectorLimit == null
                    ? Array.Empty<SectorLimits>()
                    : Array.ConvertAll(SectorLimit, sl => sl.DeepClone() as ISectorLimits),
                HoursOfWatch = HoursOfWatch,
                Links = Links == null
                    ? Array.Empty<Link>()
                    : Array.ConvertAll(Links, l => l.DeepClone() as ILink)
            };
        }

        /// <summary>
        ///     Reads the data from an XML dom
        /// </summary>
        /// <param name="node">current node to use as a starting point for reading</param>
        /// <param name="mgr">xml namespace manager</param>
        /// <returns>IFeature</returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var callSignNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}callSign", mgr);
            if (callSignNode != null && callSignNode.HasChildNodes)
            {
                CallSign = callSignNode.FirstChild?.InnerText ?? string.Empty;
            }

            var categoryOfRadioStationNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfRadioStation", mgr);
            if (categoryOfRadioStationNode != null && categoryOfRadioStationNode.HasChildNodes)
            {
                CategoryOfRadioStation = categoryOfRadioStationNode.FirstChild?.InnerText ?? string.Empty;
            }

            var estimatedRangeOffTransmissionNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}estimatedRangeOffTransmission", mgr);
            if (estimatedRangeOffTransmissionNode != null && estimatedRangeOffTransmissionNode.HasChildNodes)
            {
                EstimatedRangeOffTransmission = estimatedRangeOffTransmissionNode.FirstChild?.InnerText ?? string.Empty;
            }

            var transmissionContentNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}transmissionContent", mgr);
            if (transmissionContentNode != null && transmissionContentNode.HasChildNodes)
            {
                TransmissionContent = transmissionContentNode.FirstChild?.InnerText ?? string.Empty;
            }

            var remoteControlledNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}remoteControlled", mgr);
            if (remoteControlledNode != null && remoteControlledNode.HasChildNodes)
            {
                RemoteControlled = bool.Parse(remoteControlledNode.FirstChild?.InnerText ?? string.Empty);
            }

            var orientationNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}orientation", mgr);
            if (orientationNode != null && orientationNode.HasChildNodes)
            {
                Orientation = new Orientation();
                Orientation.FromXml(orientationNode, mgr, nameSpacePrefix);
            }

            var radioStationCommunicationDescriptionNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}radioStationCommunicationDescription", mgr);
            if (radioStationCommunicationDescriptionNodes != null && radioStationCommunicationDescriptionNodes.Count > 0)
            {
                var rdoComDescriptions = new List<RadioStationCommunicationDescription>();
                foreach (XmlNode radioStationCommunicationDescriptionNode in radioStationCommunicationDescriptionNodes)
                {
                    if (radioStationCommunicationDescriptionNode != null && radioStationCommunicationDescriptionNode.HasChildNodes)
                    {
                        var rdoComDescription = new RadioStationCommunicationDescription();
                        rdoComDescription.FromXml(radioStationCommunicationDescriptionNode, mgr, nameSpacePrefix);
                        rdoComDescriptions.Add(rdoComDescription);
                    }
                }
                RadioStationCommunicationDescription = rdoComDescriptions.ToArray();
            }

            var statusNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}status", mgr);
            if (statusNode != null && statusNode.HasChildNodes)
            {
                Status = statusNode.FirstChild?.InnerText ?? string.Empty;  
            }

            var radioCommunicationIdentifierNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}radioCommunicationIdentifier", mgr);
            if (radioCommunicationIdentifierNodes != null && radioCommunicationIdentifierNodes.Count > 0)
            {
                var rdoComIdentifiers = new List<RadioCommunicationIdentifier>();
                foreach (XmlNode radioCommunicationIdentifierNode in radioCommunicationIdentifierNodes)
                {
                    if (radioCommunicationIdentifierNode != null && radioCommunicationIdentifierNode.HasChildNodes)
                    {
                        var rdoComIdentifier = new RadioCommunicationIdentifier();
                        rdoComIdentifier.FromXml(radioCommunicationIdentifierNode, mgr, nameSpacePrefix);
                        rdoComIdentifiers.Add(rdoComIdentifier);
                    }
                }
                RadioCommunicationIdentifiers = rdoComIdentifiers.ToArray();
            }

            var sectorLimitsNode = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorLimit", mgr);
            if (sectorLimitsNode != null && sectorLimitsNode.Count > 0)
            {
                var sectorLimits = new List<SectorLimits>();
                foreach (XmlNode sectorLimitNode in sectorLimitsNode)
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

            var hoursOfWatchNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}hoursOfWatch", mgr);
            if (hoursOfWatchNode != null && hoursOfWatchNode.HasChildNodes)
            {
                HoursOfWatch = hoursOfWatchNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "RADIOT01";
        }
    }
}
