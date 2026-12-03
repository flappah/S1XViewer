using S1XViewer.Model.Interfaces;
using S1XViewer.Storage.Interfaces;
using S1XViewer.Types;
using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Model
{
    public class S122V20DataParser : DataParserBase, IS122V20DataParser
    {
        public delegate void ProgressFunction(double percentage);
        public override event IDataParser.ProgressFunction? Progress;

        private readonly IGeometryBuilderFactory _geometryBuilderFactory;
        private readonly IFeatureFactory _featureFactory;

        /// <summary>
        ///     For autofac init
        /// </summary>
        /// <param name="geometryBuilderFactory"></param>
        /// <param name="featureFactory"></param>
        /// <param name="optionsStorage"></param>
        public S122V20DataParser(IGeometryBuilderFactory geometryBuilderFactory, IFeatureFactory featureFactory, IOptionsStorage optionsStorage)
        {
            _geometryBuilderFactory = geometryBuilderFactory;
            _featureFactory = featureFactory;
            _optionsStorage = optionsStorage;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="membersNode"></param>
        /// <param name="nsManager"></param>
        /// <param name="invertLonLat"></param>
        /// <returns></returns>
        private (List<IGeoFeature> geoFeatures, List<IMetaFeature> metaFeatures, List<IInformationFeature> informationFeatures) RetrieveFeaturesFromXml(XmlNode membersNode, XmlNamespaceManager nsManager, bool invertLonLat)
        {
            var geoFeatures = new List<IGeoFeature>();
            var metaFeatures = new List<IMetaFeature>();
            var informationFeatures = new List<IInformationFeature>();

            if (membersNode != null && membersNode.HasChildNodes)
            {
                _geometryBuilderFactory.InvertLonLat = invertLonLat;

                var nsMgr = new XmlNamespaceManager(membersNode.OwnerDocument?.NameTable);
                if (membersNode != null)
                {
                    foreach (XmlAttribute attr in membersNode.OwnerDocument.DocumentElement.Attributes)
                    {
                        if (attr.Name == "xmlns")
                        {
                            // default namespace - only useful if you also use it explicitly in XPath
                            nsMgr.AddNamespace("", attr.Value); // note: XPath 1.0 can't use "" prefix directly in SelectNodes queries reliably
                        }
                        else if (attr.Name.StartsWith("xmlns:"))
                        {
                            var prefix = attr.LocalName; // e.g. "S122" instead of "xmlns:S122"
                            nsMgr.AddNamespace(prefix, attr.Value);
                        }
                    }
                }

                short i = 0;
                int max = membersNode?.ChildNodes.Count ?? 0;

                foreach (XmlNode featureNode in membersNode.ChildNodes)
                {
                    var percentage = ((double)i++ / (double)max) * 100.0;
                    Progress?.Invoke(percentage);

                    IFeature? feature = _featureFactory.FromXml(featureNode, nsManager, false, "S122")?.DeepClone();
                    if (feature is IGeoFeature geoFeature && featureNode.HasChildNodes)
                    {
                        var geometryOfMemberNode = featureNode.SelectSingleNode("S122:geometry", nsManager);  
                        if (geometryOfMemberNode != null && geometryOfMemberNode.HasChildNodes)
                        {
                            geoFeature.Geometry = _geometryBuilderFactory.Create(geometryOfMemberNode.ChildNodes[0], nsManager);
                        }

                        geoFeatures.Add(geoFeature);
                    }
                    else
                    {
                        if (feature is IMetaFeature metaFeature && featureNode.HasChildNodes) 
                        {
                            var geometryOfMemberNode = featureNode.SelectSingleNode("S122:geometry", nsManager);                           
                            if (geometryOfMemberNode != null && geometryOfMemberNode.HasChildNodes)
                            {
                                metaFeature.Geometry = _geometryBuilderFactory.Create(geometryOfMemberNode.ChildNodes[0], nsManager);
                            }

                            metaFeatures.Add(metaFeature);
                        }
                        else if (feature is IInformationFeature informationFeature && featureNode.HasChildNodes)
                        {
                            informationFeatures.Add(informationFeature);
                        }
                    }
                }

            }

            return (geoFeatures, metaFeatures, informationFeatures);
        }

        /// <summary>
        ///     Parses specified XMLDocument
        /// </summary>
        /// <param name="xmlDocument">XmlDocument</param>
        /// <returns>IS1xxDataPackage</returns>
        public async override Task<IS1xxDataPackage> ParseAsync(XmlDocument xmlDocument)
        {
            if (xmlDocument is null || xmlDocument.DocumentElement == null)
            {
                throw new ArgumentNullException(nameof(xmlDocument));
            }

            var dataPackage = new S122DataPackage
            {
                Type = S1xxTypes.S122,
                RawXmlData = xmlDocument
            };

            XmlNamespaceManager nsManager = GetAllNamespaces(xmlDocument);

            bool invertLonLat = IsSrsNameFullyQualified(xmlDocument.DocumentElement);
            string invertLonLatString = _optionsStorage.Retrieve("checkBoxInvertLonLat");
            if (!String.IsNullOrEmpty(invertLonLatString) &&
                bool.TryParse(invertLonLatString, out bool invertLonLatValue) &&
                invertLonLatValue != invertLonLat)
            {
                invertLonLat = invertLonLatValue;
            }
            _geometryBuilderFactory.InvertLonLat = invertLonLat;

            var defaultCRSString = GetSrsId(xmlDocument.DocumentElement);
            _geometryBuilderFactory.DefaultCRS = defaultCRSString;
            dataPackage.DefaultCRS = int.Parse(defaultCRSString);

            // retrieve boundingbox
            var boundingBoxNodes = xmlDocument.GetElementsByTagName("gml:boundedBy");
            if (boundingBoxNodes != null && boundingBoxNodes.Count > 0 && boundingBoxNodes[0].HasChildNodes)
            {
                dataPackage.BoundingBox = _geometryBuilderFactory.Create(boundingBoxNodes[0].FirstChild, nsManager);
                invertLonLat = _geometryBuilderFactory.InvertLonLat;
            }           

            // retrieve members
            var geoFeatures = new List<IGeoFeature>();
            var metaFeatures = new List<IMetaFeature>();
            var informationFeatures = new List<IInformationFeature>();

            await Task.Run(() =>
            {
                XmlNode membersNode = xmlDocument.DocumentElement.SelectSingleNode("S122:members", nsManager);
                if (membersNode != null)
                {
                    (geoFeatures, metaFeatures, informationFeatures) = RetrieveFeaturesFromXml(membersNode, nsManager, invertLonLat);

                    if (!invertLonLat && IsAnyPositionInverted(geoFeatures, metaFeatures))
                    {
                        invertLonLat = true;
                        (geoFeatures, metaFeatures, informationFeatures) = RetrieveFeaturesFromXml(membersNode, nsManager, invertLonLat);
                    }
                }

                Progress?.Invoke(0);
            }).ConfigureAwait(false);

            // Populate links between features
            //Parallel.ForEach(informationFeatures, (informationFeature) =>
            foreach (var informationFeature in informationFeatures)
            {
                ResolveLinks(informationFeature.Links, informationFeatures, metaFeatures, geoFeatures);
            }

            //Parallel.ForEach(metaFeatures, (metaFeature) =>
            foreach (var metaFeature in metaFeatures)
            {
                ResolveLinks(metaFeature.Links, informationFeatures, metaFeatures, geoFeatures);
            }

            //Parallel.ForEach(geoFeatures, (geoFeature) =>
            foreach (var geoFeature in geoFeatures)
            {
                ResolveLinks(geoFeature.Links, informationFeatures, metaFeatures, geoFeatures);
            }

            dataPackage.InvertLonLat = invertLonLat;
            dataPackage.GeoFeatures = geoFeatures.ToArray();
            dataPackage.MetaFeatures = metaFeatures.ToArray();
            dataPackage.InformationFeatures = informationFeatures.ToArray();
            return dataPackage;
        }

        /// <summary>
        ///     No implementation!
        /// </summary>
        /// <param name="hdf5FileName"></param>
        /// <param name="selectedDateTime"></param>
        /// <returns></returns>
        public override async Task<IS1xxDataPackage> ParseAsync(string hdf5FileName, DateTime? selectedDateTime)
        {
            return new S122DataPackage
            {
                Type = S1xxTypes.Null,
                RawXmlData = null,
                GeoFeatures = new IGeoFeature[0],
                MetaFeatures = new IMetaFeature[0],
                InformationFeatures = new IInformationFeature[0]
            };
        }

        /// <summary>
        ///     Parses specified XMLDocument
        /// </summary>
        /// <param name="xmlDocument">XmlDocument</param>
        /// <returns>IS1xxDataPackage</returns>
        public override IS1xxDataPackage Parse(XmlDocument xmlDocument)
        {
            return ParseAsync(xmlDocument).GetAwaiter().GetResult();
        }

        /// <summary>
        ///      No implementation!
        /// </summary>
        /// <param name="hdf5FileName"></param>
        /// <param name="selectedDateTime"></param>
        /// <returns></returns>
        public override IS1xxDataPackage Parse(string hdf5FileName, DateTime? selectedDateTime)
        {
            return new S122DataPackage
            {
                Type = S1xxTypes.Null,
                RawXmlData = null,
                GeoFeatures = new IGeoFeature[0],
                MetaFeatures = new IMetaFeature[0],
                InformationFeatures = new IInformationFeature[0]
            };
        }
    }
}
