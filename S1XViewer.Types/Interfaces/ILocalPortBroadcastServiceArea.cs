namespace S1XViewer.Types.Interfaces
{
    public interface ILocalPortBroadcastServiceArea : IReportableServiceArea
    {
        string RequirementsForMaintenanceOfListeningWatch { get; set; }
        string ServiceAccessProcedure { get; set; }

    }
}