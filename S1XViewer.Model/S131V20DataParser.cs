using S1XViewer.Model.Interfaces;
using S1XViewer.Storage.Interfaces;
using S1XViewer.Types;
using S1XViewer.Types.Interfaces;
using System.Xml;

namespace S1XViewer.Model
{
    public class S131V20DataParser : DataParserBase, IS131V20DataParser
    {
        public delegate void ProgressFunction(double percentage);
        public override event IDataParser.ProgressFunction? Progress;

        private readonly IGeometryBuilderFactory _geometryBuilderFactory;
        private readonly IFeatureFactory _featureFactory;

        /// <summary>
        ///     For autofac initialization
        /// </summary>
        public S131V20DataParser(IGeometryBuilderFactory geometryBuilderFactory, IFeatureFactory featureFactory, IOptionsStorage optionsStorage)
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
                            var prefix = attr.LocalName; // e.g. "S131" instead of "xmlns:S131"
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

                    IFeature? feature = _featureFactory.FromXml(featureNode, nsManager, false, "S131")?.DeepClone();
                    if (feature != null)
                    {
                        if (feature is IGeoFeature geoFeature && featureNode.HasChildNodes)
                        {
                            var geometryOfMemberNode = featureNode.SelectSingleNode("S131:geometry", nsManager);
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
                                var geometryOfMemberNode = featureNode.SelectSingleNode("S131:geometry", nsManager);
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

            }

            return (geoFeatures, metaFeatures, informationFeatures);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlDocument"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async override Task<IS1xxDataPackage> ParseAsync(XmlDocument xmlDocument)
        {
            if (xmlDocument is null || xmlDocument.DocumentElement == null)
            {
                throw new ArgumentNullException(nameof(xmlDocument));
            }

            var dataPackage = new S131DataPackage
            {
                Type = S1xxTypes.S131,
                RawXmlData = xmlDocument
            };

            XmlNamespaceManager nsManager = GetAllNamespaces(xmlDocument);

            bool invertLonLat = IsSrsNameFullyQualified(xmlDocument.DocumentElement) ;
            string invertLonLatString = _optionsStorage.Retrieve("checkBoxInvertLonLat");
            if (!String.IsNullOrEmpty(invertLonLatString) && 
                bool.TryParse(invertLonLatString, out bool invertLonLatValue) &&
                invertLonLatValue != invertLonLat)
            {
                invertLonLat = invertLonLatValue;
            }
            _geometryBuilderFactory.InvertLonLat = invertLonLat;

            string defaultCRSString = GetSrsId(xmlDocument.DocumentElement);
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
                XmlNode membersNode = xmlDocument.DocumentElement.SelectSingleNode("S131:members", nsManager);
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
            });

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
        /// 
        /// </summary>
        /// <param name="hdf5FileName"></param>
        /// <param name="selectedDateTime"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override async Task<IS1xxDataPackage> ParseAsync(string hdf5FileName, DateTime? selectedDateTime)
        {
            return new S131DataPackage
            {
                Type = S1xxTypes.Null,
                RawXmlData = null,
                GeoFeatures = Array.Empty<IGeoFeature>(),
                MetaFeatures = Array.Empty<IMetaFeature>(),
                InformationFeatures = Array.Empty<IInformationFeature>()
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlDocument"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public override IS1xxDataPackage Parse(XmlDocument xmlDocument)
        {
            return ParseAsync(xmlDocument).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hdf5FileName"></param>
        /// <param name="selectedDateTime"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IS1xxDataPackage Parse(string hdf5FileName, DateTime? selectedDateTime)
        {
            return new S131DataPackage
            {
                Type = S1xxTypes.Null,
                RawXmlData = null,
                GeoFeatures = Array.Empty<IGeoFeature>(),
                MetaFeatures = Array.Empty<IMetaFeature>(),
                InformationFeatures = Array.Empty<IInformationFeature>()
            };
        }
    }
}
