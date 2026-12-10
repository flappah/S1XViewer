using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;

namespace S1XViewer.Types.Features
{
    public class MooringBuoy : HarbourPhysicalInfrastructure, IMooringBuoy, IS131Feature
    {
        public float MaximumPermittedDraught { get; set; } = 0.0f;
        public float MaximumPermittedVesselLength { get; set; } = 0.0f;
        public float VesselLength { get; set; } = 0.0f;
        public bool VisitorsMooring { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new MooringBuoy()
            {
                FeatureName = FeatureName == null
                    ? new IFeatureName[] { new FeatureName() }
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
                    ? new ITextContent[0]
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
                MaximumPermittedDraught = MaximumPermittedDraught,
                MaximumPermittedVesselLength = MaximumPermittedVesselLength,
                VesselLength = VesselLength,
                VisitorsMooring = VisitorsMooring,
                Geometry = Geometry,
                Links = Links == null
                    ? new ILink[0]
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

            var maximumPermittedDraughtNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}maximumPermittedDraught", mgr);
            if (maximumPermittedDraughtNode != null &&
                maximumPermittedDraughtNode.HasChildNodes &&
                float.TryParse(maximumPermittedDraughtNode.FirstChild?.InnerText, out float maximumPermittedDraughtValue))
            {
                MaximumPermittedDraught = maximumPermittedDraughtValue;
            }

            var maximumPermittedVesselLengthNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}maximumPermittedVesselLength", mgr);
            if (maximumPermittedVesselLengthNode != null &&
                maximumPermittedVesselLengthNode.HasChildNodes &&
                float.TryParse(maximumPermittedVesselLengthNode.FirstChild?.InnerText, out float maximumPermittedVesselLengthValue))
            {
                MaximumPermittedVesselLength = maximumPermittedVesselLengthValue;
            }

            var vesselLengthNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}vesselLength", mgr);
            if (vesselLengthNode != null &&
                vesselLengthNode.HasChildNodes &&
                float.TryParse(vesselLengthNode.FirstChild?.InnerText, out float vesselLengthValue))
            {
                VesselLength = vesselLengthValue;
            }

            var visitorsMooringNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}visitorsMooring", mgr);
            if (visitorsMooringNode != null &&
                visitorsMooringNode.HasChildNodes &&
                bool.TryParse(visitorsMooringNode.FirstChild?.InnerText, out bool visitorsMooringValue))
            {
                VisitorsMooring = visitorsMooringValue;
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "MORFAC03";
        }
    }
}
