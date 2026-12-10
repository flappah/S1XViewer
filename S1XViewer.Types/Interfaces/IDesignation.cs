namespace S1XViewer.Types.Interfaces
{
    public interface IDesignation : IComplexType
    {
        string DesignationIdentifier { get; set; }
        string DesignationScheme { get; set; }
        string Jurisdiction { get; set; }
        string Text { get; set; }
    }
}