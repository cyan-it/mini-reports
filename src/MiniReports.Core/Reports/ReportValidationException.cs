namespace MiniReports.Core.Reports;

/// <summary>Invalid input for a new report. The message is meant to be shown to the caller (human or AI).</summary>
public class ReportValidationException(string message) : Exception(message);
