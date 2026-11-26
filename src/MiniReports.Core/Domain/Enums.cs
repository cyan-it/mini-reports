namespace MiniReports.Core.Domain;

public enum Region { North, South, East, West }

public enum Category { Hardware, Software, Services, Training }

public enum OrderStatus { Open, Completed, Cancelled }

/// <summary>How a report groups its orders.</summary>
public enum Grouping { Region, Category, Status, Month, Customer }

public enum ReportStatus { Draft, Published }

/// <summary>Who created a report. Stored as "human" / "ai".</summary>
public enum Creator { Human, Ai }
