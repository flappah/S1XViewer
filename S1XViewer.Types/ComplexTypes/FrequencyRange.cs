using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class FrequencyRange : ComplexTypeBase, IFrequencyRange
    {
        public string FrequencyLimitLower { get; set; } = string.Empty;
        public string FrequencyLimitUpper { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new FrequencyRange
            {
                FrequencyLimitLower = FrequencyLimitLower,
                FrequencyLimitUpper = FrequencyLimitUpper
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
            var frequencyLimitLowerNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}frequencyLimitLower", mgr);
            if (frequencyLimitLowerNode != null && frequencyLimitLowerNode.HasChildNodes)
            {
                FrequencyLimitLower = frequencyLimitLowerNode.FirstChild?.InnerText ?? string.Empty;
            }

            var frequencyLimitUpperNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}frequencyLimitUpper", mgr);
            if (frequencyLimitUpperNode != null && frequencyLimitUpperNode.HasChildNodes)
            {
                FrequencyLimitUpper = frequencyLimitUpperNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }
    }
}
