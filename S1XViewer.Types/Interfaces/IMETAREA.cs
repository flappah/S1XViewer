namespace S1XViewer.Types.Interfaces
{
    public interface IMETAREA : IGeoFeature
    {
        string IdNAVAREA { get; set; }
        IOnlineResource[] OnlineResource { get; set; }
    }
}