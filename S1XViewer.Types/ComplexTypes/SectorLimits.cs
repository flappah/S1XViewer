using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class SectorLimits : ComplexTypeBase, ISectorLimits
    {
        public ISectorLimit SectorLimitOne { get; set; } = new SectorLimit();
        public ISectorLimit SectorLimitTwo { get; set; } = new SectorLimit();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new SectorLimits
            {
                SectorLimitOne = (ISectorLimit)SectorLimitOne.DeepClone(),
                SectorLimitTwo = (ISectorLimit)SectorLimitTwo.DeepClone()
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
            var sectorLimitOneNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorLimitOne", mgr);
            if (sectorLimitOneNode != null && sectorLimitOneNode.HasChildNodes)
            {
                SectorLimitOne = new SectorLimit();
                SectorLimitOne.FromXml(sectorLimitOneNode, mgr);
            }

            var sectorLimitTwoNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}sectorLimitTwo", mgr);
            if (sectorLimitTwoNode != null && sectorLimitTwoNode.HasChildNodes)
            {
                SectorLimitTwo = new SectorLimit();
                SectorLimitTwo.FromXml(sectorLimitTwoNode, mgr);
            }

            return this;
        }
    }
}
