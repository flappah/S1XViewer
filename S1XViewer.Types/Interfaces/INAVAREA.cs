namespace S1XViewer.Types.Interfaces
{
    public interface INAVAREA : IGeoFeature
    {
        string IdNAVAREA { get; set; }
        IOnlineResource[] OnlineResource { get; set; }
    }
}