using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class SectorLimit : ComplexTypeBase, ISectorLimit
    {
        public string SectorBearing { get; set; } = string.Empty;
        public string SectorLineLength { get; set; } = string.Empty;

        /// <summary>
        ///     
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new SectorLimit
            {
                SectorBearing = SectorBearing,
                SectorLineLength = SectorLineLength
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
            var sectorBearingNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorBearing", mgr);
            if (sectorBearingNode != null && sectorBearingNode.HasChildNodes)
            {
                SectorBearing = sectorBearingNode.FirstChild?.InnerText ?? string.Empty;
            }

            var sectorLineLengthNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorLineLength", mgr);
            if (sectorLineLengthNode != null && sectorLineLengthNode.HasChildNodes)
            {
                SectorLineLength = sectorLineLengthNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }
    }
}
