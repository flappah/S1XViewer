using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Types.ComplexTypes
{
    public class Designation : ComplexTypeBase, IDesignation
    {
        public string DesignationScheme { get; set; } = string.Empty;
        public string DesignationIdentifier { get; set; } = string.Empty;
        public string Jurisdiction { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IComplexType DeepClone()
        {
            return new Designation
            {
                DesignationScheme = DesignationScheme,
                DesignationIdentifier = DesignationIdentifier,
                Jurisdiction = Jurisdiction,
                Text = Text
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
            var designationSchemeNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}designationScheme", mgr);
            if (designationSchemeNode != null && designationSchemeNode.HasChildNodes)
            {
                DesignationScheme = designationSchemeNode.FirstChild?.InnerText ?? string.Empty;
            }

            var designationIdentifierNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}designationIdentifier", mgr);
            if (designationIdentifierNode != null && designationIdentifierNode.HasChildNodes)
            {
                DesignationIdentifier = designationIdentifierNode.FirstChild?.InnerText ?? string.Empty;
            }

            var jurisdicitonNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}jurisdiction", mgr);
            if (jurisdicitonNode != null && jurisdicitonNode.HasChildNodes)
            {
                Jurisdiction = jurisdicitonNode.FirstChild?.InnerText ?? string.Empty;
            }

            var textNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}text", mgr);
            if (textNode != null && textNode.HasChildNodes)
            {
                Text = textNode.FirstChild?.InnerText ?? string.Empty;
            }

            return this;
        }
    }
}
