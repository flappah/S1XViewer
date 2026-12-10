namespace S1XViewer.Types.Interfaces
{
    public interface ISectorLimit : IComplexType
    {
        string SectorBearing { get; set; }
        string SectorLineLength { get; set; }
    }
}