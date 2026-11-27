using Esri.ArcGISRuntime.Geometry;
using GeoAPI.CoordinateSystems;
using GeoAPI.CoordinateSystems.Transformations;
using GeoAPI.Geometries;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using S1XViewer.Base;
using S1XViewer.Model.Interfaces;
using S1XViewer.Storage.Interfaces;
using S1XViewer.Types.Interfaces;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;

namespace S1XViewer.Model
{
    public abstract class DataParserBase : IDataParser
    {
        protected IOptionsStorage _optionsStorage;
        protected SynchronizationContext? _syncContext;

        public abstract event IDataParser.ProgressFunction? Progress;

        /// <summary>
        ///     Retrieves the srsName attribute from somewhere in the Xmldocument and makes sure it is a numerical value
        /// </summary>
        /// <param name="node">start node to look in</param>
        /// <returns>string representing the coordinate reference system</returns>
        protected string GetSrsId(XmlNode node)
        {
            string defaultCRSString;
            var srsNode = node.SelectSingleNode("//*[@srsName]");
            if (srsNode != null)
            {
                defaultCRSString = srsNode.Attributes["srsName"].InnerText;
                if (defaultCRSString.Contains(":"))
                {
                    defaultCRSString = defaultCRSString.LastPart(":");
                }
            }
            else
            {
                defaultCRSString = _optionsStorage.Retrieve("comboBoxCRS");
            }

            if (String.IsNullOrEmpty(defaultCRSString) || !defaultCRSString.IsNumeric())
            {
                defaultCRSString = "4326"; // wgs84 is default
            }

            return defaultCRSString;
        }

        /// <summary>
        ///     Retrieves the srsName as an integer from somewhere in the Xmldocument and makes sure it is a numerical value
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected int GetSrsIdAsInt(XmlNode node)
        {
            string srsId = GetSrsId(node);
            if (int.TryParse(srsId, out int crsId))
            {
                return crsId;
            }
            return 4326; // wgs84 is default
        }

        /// <summary>
        ///     Returns true if the srsName is fully qualified, i.e. urn:ogc:def:crs:EPSG::4326 or http://www.opengis.net/def/crs/EPSG/0/4326
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected static bool IsSrsNameFullyQualified(XmlNode node)
        {
            var srsNode = node.SelectSingleNode("//*[@srsName]");
            if (srsNode != null && srsNode.Attributes != null && srsNode.Attributes["srsName"] != null)
            {
                var defaultCRSString = srsNode.Attributes["srsName"]?.InnerText ?? "";
                if (defaultCRSString.Contains(':'))
                {
                    //urn:ogc:def:crs:EPSG::4326
                    var stringParts = defaultCRSString.Split(':');
                    if (stringParts.Contains("def") && stringParts.Contains("crs") && stringParts.Contains("EPSG"))
                    {
                        return true;
                    }
                }
                else if (defaultCRSString.Contains('/'))
                {
                    //http://www.opengis.net/def/crs/EPSG/0/4326
                    var stringParts = defaultCRSString.Split('/');
                    if (stringParts.Contains("def") && stringParts.Contains("crs") && stringParts.Contains("EPSG"))
                    {
                        return true;
                    }
                }

                return false;
            }
            else
            {
                return false;   
            }
        }

        /// <summary>
        ///     Finds the UTM zone if applicable
        /// </summary>
        /// <param name="crsId">CRS id</param>
        /// <returns>UTM zone including north or sound. Empty is no UTM</returns>
        protected string FindUtmZone(int crsId)
        {
            var assemblyPath = Assembly.GetAssembly(GetType())?.Location ?? "";
            string folder = Path.GetDirectoryName(assemblyPath) ?? "";

            try
            {
                string[] allCrs = File.ReadAllLines($@"{folder}\crs.csv");
                var crsLines = allCrs.ToList().Where(q => q.Contains(crsId + ",")).ToList();
                if (crsLines != null && crsLines.Count > 0)
                {
                    string crsLine = crsLines.Last();
                    if (crsLine.Contains("UTM"))
                    {
                        var utmZone = crsLine.Substring(crsLine.IndexOf("UTM") + 3, crsLine.Length - crsLine.IndexOf("UTM") - 3).Trim().Replace("Zone", "").Replace("zone", "");
                        return utmZone;
                    }
                }
            }
            catch (Exception) { }

            return string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="point"></param>
        /// <param name="utmZone"> </param>
        /// <returns></returns>
        protected Coordinate TransformUTMToWGS84(Coordinate point, string utmZone)
        {
            CoordinateSystemFactory csFact = new CoordinateSystemFactory();
            CoordinateTransformationFactory ctFact = new CoordinateTransformationFactory();

            string wgs84SpatialRefWKT =
                @"GEOGCS[""GCS_WGS_1984"",DATUM[""D_WGS_1984"",SPHEROID[""WGS_1984"",6378137,298.257223563]],PRIMEM[""Greenwich"",0],UNIT[""Degree"",0.0174532925199433]]";

            ICoordinateSystem wgs84 = csFact.CreateFromWkt(wgs84SpatialRefWKT);

            if (int.TryParse(utmZone.ToUpper().Replace("N", "").Replace("S", ""), out int utmNumber))
            {
                IProjectedCoordinateSystem utm = ProjectedCoordinateSystem.WGS84_UTM(utmNumber, utmZone.ToUpper().Contains("N"));
                ICoordinateTransformation trans = ctFact.CreateFromCoordinateSystems(utm, wgs84);

                Coordinate tCoord = trans.MathTransform.Transform(point);
                return tCoord;
            }

            throw new InvalidCastException($"Could not convert zone '{utmZone}' to int!");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        protected Coordinate[] TransformListUTMToWGS84(Coordinate[] points, string utmZone)
        {
            CoordinateSystemFactory csFact = new CoordinateSystemFactory();
            CoordinateTransformationFactory ctFact = new CoordinateTransformationFactory();

            string wgs84SpatialRefWKT =
                @"GEOGCS[""GCS_WGS_1984"",DATUM[""D_WGS_1984"",SPHEROID[""WGS_1984"",6378137,298.257223563]],PRIMEM[""Greenwich"",0],UNIT[""Degree"",0.0174532925199433]]";

            ICoordinateSystem wgs84 = csFact.CreateFromWkt(wgs84SpatialRefWKT);

            if (int.TryParse(utmZone.ToUpper().Replace("N", "").Replace("S", ""), out int utmNumber))
            {
                IProjectedCoordinateSystem utm = ProjectedCoordinateSystem.WGS84_UTM(utmNumber, utmZone.ToUpper().Contains("N"));
                ICoordinateTransformation trans = ctFact.CreateFromCoordinateSystems(utm, wgs84);

                Coordinate[] tpoints = trans.MathTransform.TransformList(points).ToArray();
                return tpoints;
            }

            throw new InvalidCastException($"Could not convert zone '{utmZone}' to int!");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xDoc"></param>
        /// <returns></returns>
        protected XmlNamespaceManager GetAllNamespaces(XmlDocument xDoc)
        {
            XmlNamespaceManager result = new XmlNamespaceManager(xDoc.NameTable);

            IDictionary<string, string> localNamespaces = null;
            XPathNavigator xNav = xDoc.CreateNavigator();
            while (xNav.MoveToFollowing(XPathNodeType.Element))
            {
                localNamespaces = xNav.GetNamespacesInScope(XmlNamespaceScope.Local);
                foreach (var localNamespace in localNamespaces)
                {
                    string prefix = localNamespace.Key;
                    if (string.IsNullOrEmpty(prefix))
                        prefix = "DEFAULT";

                    result.AddNamespace(prefix, localNamespace.Value);
                }
            }

            return result;
        }

        /// <summary>
        ///     Checks if any position in the supplied geo- meta features is inverted, i.e. lat > 90.0 or lat < -90.0
        /// </summary>
        /// <param name="geoFeatures"></param>
        /// <param name="metaFeatures"></param>
        /// <returns></returns>
        protected bool IsAnyPositionInverted(List<IGeoFeature> geoFeatures, List<IMetaFeature> metaFeatures)
        {
            if (geoFeatures != null && geoFeatures.Count > 0) 
            {
                foreach (var feature in geoFeatures)
                {
                    if (feature.Geometry != null)
                    {
                        Esri.ArcGISRuntime.Geometry.Geometry boundary = feature.Geometry.Boundary();
                        if (boundary != null)
                        {

                            switch (feature.Geometry)
                            {
                                case Esri.ArcGISRuntime.Geometry.Polyline:
                                    foreach (var part in ((Esri.ArcGISRuntime.Geometry.Polyline)feature.Geometry).Parts)
                                    {
                                        foreach (var point in part.Points)
                                        {
                                            if (point.Y < -90.0 || point.Y > 90.0)
                                            {
                                                return true;
                                            }
                                        }
                                    }

                                    break;

                                case Esri.ArcGISRuntime.Geometry.Polygon:
                                    foreach (var part in ((Esri.ArcGISRuntime.Geometry.Polygon)feature.Geometry).Parts)
                                    {
                                        foreach (var point in part.Points)
                                        {
                                            if (point.Y < -90.0 || point.Y > 90.0)
                                            {
                                                return true;
                                            }
                                        }
                                    }

                                    break;

                                case Esri.ArcGISRuntime.Geometry.MapPoint:
                                    if (((Esri.ArcGISRuntime.Geometry.MapPoint)feature.Geometry).Y < -90.0 ||
                                        ((Esri.ArcGISRuntime.Geometry.MapPoint)feature.Geometry).Y > 90.0)
                                    { return true; }

                                    break;
                            }
                        }
                    }
                }
            }

            if (metaFeatures !=null && metaFeatures.Count > 0)
            {

            }

            return false;
        }
        
        /// <summary>
        ///     Parses specified XMLDocument. Async version
        /// </summary>
        /// <param name="xmlDocument">XmlDocument</param>
        /// <returns>IS1xxDataPackage</returns>
        public abstract Task<IS1xxDataPackage> ParseAsync(System.Xml.XmlDocument xmlDocument);

        /// <summary>
        ///     Parses specified HDF5 file. Async version
        /// </summary>
        /// <param name="hdf5FileName">HDF5 file name</param>
        /// <param name="selectedDateTime">selected datetime to render data on</param>
        /// <returns>IS1xxDataPackage</returns>
        public abstract Task<IS1xxDataPackage> ParseAsync(string hdf5FileName, DateTime? selectedDateTime);

        /// <summary>
        /// Parses specified XMLDocument. 
        /// </summary>
        /// <param name="xmlDocument">XmlDocument</param>
        /// <returns>IS1xxDataPackage</returns>

        public abstract IS1xxDataPackage Parse(System.Xml.XmlDocument xmlDocument);

        /// <summary>
        ///     Parses specified HDF5 file
        /// </summary>
        /// <param name="hdf5FileName">HDF5 file name</param>
        /// <param name="selectedDateTime">selected datetime to render data on</param>
        /// <returns>IS1xxDataPackage</returns>
        public abstract IS1xxDataPackage Parse(string hdf5FileName, DateTime? selectedDateTime);

        /// <summary>
        /// Resolves specified links by looking in the specified lists for the requested ID's
        /// </summary>
        /// <param name="links">ILink[]</param>
        /// <param name="informationFeatures">List<IInformationFeature></param>
        /// <param name="metaFeatures">List<IMetaFeature></param>
        /// <param name="geoFeatures">List<IGeoFeature></param>
        protected void ResolveLinks(ILink[] links, List<IInformationFeature> informationFeatures, List<IMetaFeature> metaFeatures, List<IGeoFeature> geoFeatures)
        {
            if (links == null)
            {
                return;
            }

            foreach (ILink link in links)
            {
                int foundInfoFeatureIndex =
                    informationFeatures.FindIndex(ftr =>
                        !String.IsNullOrEmpty(ftr.Id) &&
                        ftr.Id.Contains(link.Href.Replace("#", "")));

                if (foundInfoFeatureIndex != -1)
                {
                    link.Offset = $"I_{foundInfoFeatureIndex}";
                    link.LinkedFeature = informationFeatures[foundInfoFeatureIndex].DeepClone();
                }
                else
                {
                    int foundMetaFeatureIndex =
                        metaFeatures.FindIndex(ftr =>
                            !String.IsNullOrEmpty(ftr.Id) &&
                            ftr.Id.Contains(link.Href.Replace("#", "")));

                    if (foundMetaFeatureIndex != -1)
                    {
                        link.Offset = $"M_{foundMetaFeatureIndex}";
                        link.LinkedFeature = metaFeatures[foundMetaFeatureIndex].DeepClone();
                    }
                    else
                    {
                        int foundGeoFeatureIndex =
                            geoFeatures.FindIndex(ftr =>
                                !String.IsNullOrEmpty(ftr.Id) &&
                                ftr.Id.Contains(link.Href.Replace("#", "")));

                        if (foundGeoFeatureIndex != -1)
                        {
                            link.Offset = $"G_{foundGeoFeatureIndex}";
                            link.LinkedFeature = geoFeatures[foundGeoFeatureIndex].DeepClone();
                        }
                    }
                }
            }
        }
    }
}
