namespace S1XViewer.Types.Interfaces
{
    public interface IFrequencyRange : IComplexType
    {
        string FrequencyLimitLower { get; set; }
        string FrequencyLimitUpper { get; set; }
    }
}