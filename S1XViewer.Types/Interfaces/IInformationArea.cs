namespace S1XViewer.Types.Interfaces
{
    public interface IInformationArea : IGeoFeature
    {
        string ActionOrActivity { get; set; }
        string CategoryOfRelationShip { get; set; }
    }
}