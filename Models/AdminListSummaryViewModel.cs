namespace GiayPho.Models;

public sealed record AdminListSummaryViewModel(
    int Total,
    bool HasFilters,
    string ObjectName,
    string ResetAction,
    string SummaryId,
    string ResetId,
    string ResetController = "Admin",
    string? ResetFragment = null,
    bool ShowUnfilteredTotal = true)
{
    public string Message => !HasFilters
        ? ShowUnfilteredTotal ? $"Tổng cộng {Total} {ObjectName}." : ""
        : Total > 0
            ? $"Tìm thấy {Total} {ObjectName}."
            : $"Không tìm thấy {ObjectName} phù hợp.";
}
