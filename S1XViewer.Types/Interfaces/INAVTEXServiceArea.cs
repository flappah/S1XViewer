namespace S1XViewer.Types.Interfaces
{
    public interface INAVTEXServiceArea : IGeoFeature
    {
        string IdNAVAREA { get; set; }
        string Nationality { get; set; }
        string TransmitterIdentificationCharacter { get; set; }
        string TypeOfNAVTEXService { get; set; }
    }
}