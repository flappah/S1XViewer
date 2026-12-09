namespace S1XViewer.Types.Interfaces
{
    public interface IWeatherForecastAndWarningArea : IGeoFeature
    {
        string CategoryOfForecastOrWarningArea { get; set; }
        string Nationality { get; set; }
        string Status { get; set; }
    }
}