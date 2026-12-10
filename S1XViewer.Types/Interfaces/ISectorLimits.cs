namespace S1XViewer.Types.Interfaces
{
    public interface ISectorLimits : IComplexType
    {
        ISectorLimit SectorLimitOne { get; set; }
        ISectorLimit SectorLimitTwo { get; set; }
    }
}