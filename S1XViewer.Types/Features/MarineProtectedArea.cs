using S1XViewer.Types.ComplexTypes;
using S1XViewer.Types.Interfaces;
using S1XViewer.Types.Links;
using System.Xml;

namespace S1XViewer.Types.Features
{
    public class MarineProtectedArea : GeoFeatureBase, IMarineProtectedArea, IS122Feature
    {
        public string[] CategoryOfMarineProtectedArea { get; set; } = Array.Empty<string>();
        public string[] CategoryOfRestrictedArea { get; set; } = Array.Empty<string>();
        public string Jurisdiction { get; set; } = string.Empty;
        public string[] Restriction { get; set; } = Array.Empty<string>();
        public string[] Status { get; set; } = Array.Empty<string>();
        public IDesignation[] Designation { get; set; } = Array.Empty<IDesignation>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IFeature DeepClone()
        {
            return new MarineProtectedArea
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
                CategoryOfMarineProtectedArea = CategoryOfMarineProtectedArea == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(CategoryOfMarineProtectedArea, s => s),
                CategoryOfRestrictedArea = CategoryOfRestrictedArea == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(CategoryOfRestrictedArea, s => s),
                Jurisdiction = Jurisdiction ?? "",
                Restriction = Restriction == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(Restriction, s => s),
                Status = Status == null
                    ? Array.Empty<string>()
                    : Array.ConvertAll(Status, s => s),
                Links = Links == null
                    ? Array.Empty<Link>()
                    : Array.ConvertAll(Links, l => l.DeepClone() as ILink)
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlDoc"></param>
        /// <returns></returns>
        public override IFeature FromXml(System.Xml.XmlNode node, System.Xml.XmlNamespaceManager mgr, string nameSpacePrefix = "")
        {
            if (node == null)
                return this;

            if (mgr == null)
                return this;

            base.FromXml(node, mgr, nameSpacePrefix);

            var categoryOfMarineProtectedAreaNodes = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfMarineProtectedArea", mgr);
            if (categoryOfMarineProtectedAreaNodes != null && categoryOfMarineProtectedAreaNodes.HasChildNodes)
            {
                var categories = new List<string>();
                foreach (XmlNode categoryOfMarineProtectedAreaNode in categoryOfMarineProtectedAreaNodes.ChildNodes)
                {
                    if (categoryOfMarineProtectedAreaNode != null && categoryOfMarineProtectedAreaNode.HasChildNodes)
                    {
                        categories.Add(categoryOfMarineProtectedAreaNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }

                categories.Sort();
                CategoryOfMarineProtectedArea = categories.ToArray();
            }

            var categoryOfRestrictedAreaNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}categoryOfRestrictedArea", mgr);
            if (categoryOfRestrictedAreaNodes != null && categoryOfRestrictedAreaNodes.Count > 0)
            {
                var categories = new List<string>();
                foreach(XmlNode categoryOfRestrictedAreaNode in categoryOfRestrictedAreaNodes)
                {
                    if (categoryOfRestrictedAreaNode != null && categoryOfRestrictedAreaNode.HasChildNodes)
                    {
                        categories.Add(categoryOfRestrictedAreaNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }

                categories.Sort();
                CategoryOfRestrictedArea = categories.ToArray();
            }

            var jurisdictionNode = node.SelectSingleNode($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}jurisdiction", mgr);
            if (jurisdictionNode != null && jurisdictionNode.HasChildNodes)

            {
                Jurisdiction = jurisdictionNode.FirstChild?.InnerText ?? string.Empty;
            }

            var restrictionNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}restriction", mgr);
            if (restrictionNodes != null && restrictionNodes.Count > 0)
            {
                var restrictions = new List<string>();
                foreach (XmlNode restrictionNode in restrictionNodes)
                {
                    if (restrictionNode != null && restrictionNode.HasChildNodes)
                    {
                        restrictions.Add(restrictionNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }

                restrictions.Sort();
                Restriction = restrictions.ToArray();
            }

            var statusNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}status", mgr);
            if (statusNodes != null && statusNodes.Count > 0)
            {
                var statuses = new List<string>();
                foreach (XmlNode statusNode in statusNodes)
                {
                    if (statusNode != null && statusNode.HasChildNodes)
                    {
                        statuses.Add(statusNode.FirstChild?.InnerText ?? string.Empty);
                    }
                }

                statuses.Sort();
                Status = statuses.ToArray();
            }

            var designationNodes = node.SelectNodes($"{(String.IsNullOrEmpty(nameSpacePrefix) ? "" : $"{nameSpacePrefix}:")}designation", mgr);
            if (designationNodes != null && designationNodes.Count > 0)
            {
                var designations = new List<IDesignation>();
                foreach (XmlNode designationNode in designationNodes)
                {
                    if (designationNode != null && designationNode.HasChildNodes)
                    {
                        var designation = new Designation();
                        designations.Add(designation.FromXml(designationNode, mgr, nameSpacePrefix) as IDesignation);
                    }
                }
                Designation = designations.ToArray();
            }

            return this;
        }

        /// <summary>
        ///     Generates the feature code necessary for portrayal
        /// </summary>
        /// <returns></returns>
        public override string GetSymbolName(string nameSpacePrefix = "")
        {
            return "MPAPOINT";
        }
    }
}
