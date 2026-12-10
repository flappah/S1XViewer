using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class RadioCommunicationIdentifier : ComplexTypeBase, IRadioCommunicationIdentifier
    {
        public string[] CallSign { get; set; } = Array.Empty<string>();
        public string[] MMSICode { get; set; } = Array.Empty<string>();
        public string[] SelectiveCallNumber { get; set; } = Array.Empty<string>();
        public string[] CoastStationIdentifier { get; set; } = Array.Empty<string>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new RadioCommunicationIdentifier
            {
                CallSign = CallSign == null ? Array.Empty<string>() : Array.ConvertAll(CallSign, fn => fn),
                MMSICode = MMSICode == null ? Array.Empty<string>() : Array.ConvertAll(MMSICode, fn => fn),
                SelectiveCallNumber = SelectiveCallNumber == null ? Array.Empty<string>() : Array.ConvertAll(SelectiveCallNumber, fn => fn),
                CoastStationIdentifier = CoastStationIdentifier == null ? Array.Empty<string>() : Array.ConvertAll(CoastStationIdentifier, fn => fn)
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
            var callSignNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}callSign", mgr);
            if (callSignNodes != null && callSignNodes.Count > 0)
            {
                var callSigns = new List<string>();
                foreach (XmlNode callSignNode in callSignNodes)
                {
                    if (callSignNode != null && callSignNode.HasChildNodes)
                    {
                        callSigns.Add(callSignNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }
                CallSign = callSigns.ToArray();
            }

            var mmsiCodeNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}mMSICode", mgr);
            if (mmsiCodeNodes != null && mmsiCodeNodes.Count > 0)
            {
                var mmsiCodes = new List<string>();
                foreach (XmlNode mmsiCodeNode in mmsiCodeNodes)
                {
                    if (mmsiCodeNode != null && mmsiCodeNode.HasChildNodes)
                    {
                        mmsiCodes.Add(mmsiCodeNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }
                MMSICode = mmsiCodes.ToArray();
            }

            var selectiveCallNumberNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}selectiveCallNumber", mgr);
            if (selectiveCallNumberNodes != null && selectiveCallNumberNodes.Count > 0)
            {
                var callNumbers = new List<string>();
                foreach (XmlNode callNumberNode in selectiveCallNumberNodes)
                {
                    if (callNumberNode != null && callNumberNode.HasChildNodes)
                    {
                        callNumbers.Add(callNumberNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }
                SelectiveCallNumber = callNumbers.ToArray();
            }

            var coastStationIdentifierNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}coastStationIdentifier", mgr);
            if (coastStationIdentifierNodes != null && coastStationIdentifierNodes.Count > 0)
            {
                var identifiers = new List<string>();
                foreach (XmlNode coastStationIdentifierNode in coastStationIdentifierNodes)
                {
                    if (coastStationIdentifierNode != null && coastStationIdentifierNode.HasChildNodes)
                    {
                        identifiers.Add(coastStationIdentifierNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }
                CoastStationIdentifier = identifiers.ToArray();
            }

            return this;
        }
    }
}
