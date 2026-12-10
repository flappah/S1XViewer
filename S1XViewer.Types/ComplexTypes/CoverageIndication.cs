using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class CoverageIndication : ComplexTypeBase, ICoverageIndication
    {
        public string MinimumReceivedPower { get; set; } = string.Empty;
        public string PresumedReceiverAntennaHeight { get; set; } = string.Empty;
        public string MinimumSignalToInterferenceRatio { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new CoverageIndication
            {
                MinimumReceivedPower = MinimumReceivedPower,
                PresumedReceiverAntennaHeight = PresumedReceiverAntennaHeight,
                MinimumSignalToInterferenceRatio = MinimumSignalToInterferenceRatio
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="mgr"></param>
        /// <param name="nameSpacePrefix"></param>
        /// <returns></returns>
        public override IComplexType FromXml(XmlNode node, XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            var minimumReceivedPowerNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}MinimumReceivedPower", mgr);
            if (minimumReceivedPowerNode != null && minimumReceivedPowerNode.HasChildNodes)
            {
                MinimumReceivedPower = minimumReceivedPowerNode.FirstChild?.InnerText ?? string.Empty;
            }

            var presumesReceiverAntennaHeightNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}PresumedReceiverAntennaHeight", mgr);
            if (presumesReceiverAntennaHeightNode != null && presumesReceiverAntennaHeightNode.HasChildNodes)
            {
                PresumedReceiverAntennaHeight = presumesReceiverAntennaHeightNode.FirstChild?.InnerText ?? string.Empty;
            }

            var minimumSignalToInterferenceRatioNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}MinimumSignalToInterferenceRatio", mgr);
            if (minimumSignalToInterferenceRatioNode != null && minimumSignalToInterferenceRatioNode.HasChildNodes)
            {
                MinimumSignalToInterferenceRatio = minimumSignalToInterferenceRatioNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }
    }
}
