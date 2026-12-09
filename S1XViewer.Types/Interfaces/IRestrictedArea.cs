namespace S1XViewer.Types.Interfaces
{
    public interface IRestrictedArea : IGeoFeature
    {
        string[] CategoryOfRestrictedArea { get; set; }
        string[] Restriction { get; set; }
        string[] Status { get; set; }
    }
}