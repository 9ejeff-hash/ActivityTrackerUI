using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

public class ActivityManager
{
    public Dictionary<string, ActiveSession> activeSessions = new();
    public List<ActivityRecord> activityLog = new();

    public Dictionary<string, string> badgeToName = new();

    // =====================================================
    // 🟢 DAILY FILE (NEW SYSTEM)
    // =====================================================
    private string logFile =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
        $"activityLog_{DateTime.Now:yyyy-MM-dd}.xlsx");

    private string operatorFile =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OperatorsID.xlsx");

    public ActivityManager()
    {
        LoadOperators();
        LoadLog();
    }

    // =====================================================
    // 🟢 NORMALIZE BADGE
    // =====================================================
    public string NormalizeBadge(string badge)
    {
        if (string.IsNullOrWhiteSpace(badge))
            return "";

        badge = badge.Trim().ToUpper();

        if (badge.StartsWith("ID"))
            badge = badge.Substring(2);

        badge = badge.Trim().TrimStart('0');

        return badge;
    }

    // =====================================================
    // 🟢 LOAD OPERATORS (Badge → Name)
    // =====================================================
    private void LoadOperators()
    {
        badgeToName.Clear();

        if (!File.Exists(operatorFile))
        {
            System.Diagnostics.Debug.WriteLine("Operators file not found.");
            return;
        }

        using var workbook = new XLWorkbook(operatorFile);
        var ws = workbook.Worksheet(1);

        int row = 2;

        while (!ws.Cell(row, 1).IsEmpty())
        {
            string badge = NormalizeBadge(ws.Cell(row, 1).GetString());
            string first = ws.Cell(row, 2).GetString().Trim();
            string last = ws.Cell(row, 4).GetString().Trim();

            string fullName = $"{first} {last}";

            if (!badgeToName.ContainsKey(badge))
                badgeToName.Add(badge, fullName);

            row++;
        }
    }

    public string GetOperatorName(string badgeId)
    {
        badgeId = NormalizeBadge(badgeId);

        if (badgeToName.ContainsKey(badgeId))
            return badgeToName[badgeId];

        return "INVALID BADGE";
    }

    // =====================================================
    // 🟢 LOAD DAILY LOG
    // =====================================================
    private void LoadLog()
    {
        activityLog.Clear();

        if (!File.Exists(logFile))
            return;

        using var workbook = new XLWorkbook(logFile);
        var ws = workbook.Worksheet(1);

        int row = 2;

        while (!ws.Cell(row, 1).IsEmpty())
        {
            try
            {
                var badge = NormalizeBadge(ws.Cell(row, 1).GetString());
                var activity = ws.Cell(row, 3).GetString();

                if (!ws.Cell(row, 4).TryGetValue<DateTime>(out var start) ||
                    !ws.Cell(row, 5).TryGetValue<DateTime>(out var end))
                {
                    row++;
                    continue;
                }

                activityLog.Add(new ActivityRecord
                {
                    badgeId = badge,
                    Activity = activity,
                    StartTime = start,
                    EndTime = end,
                    Duration = end - start
                });
            }
            catch { }

            row++;
        }
    }

    // =====================================================
    // 🟢 START ACTIVITY
    // =====================================================
    public void StartActivity(string badgeId, string activity)
    {
        badgeId = NormalizeBadge(badgeId);

        activeSessions[badgeId] = new ActiveSession
        {
            badgeId = badgeId,
            Activity = activity,
            StartTime = DateTime.Now
        };
    }

    // =====================================================
    // 🟢 END ACTIVITY
    // =====================================================
    public ActivityRecord EndActivity(string badgeId)
    {
        badgeId = NormalizeBadge(badgeId);

        if (!activeSessions.ContainsKey(badgeId))
            return null;

        var session = activeSessions[badgeId];
        var endTime = DateTime.Now;

        var record = new ActivityRecord
        {
            badgeId = badgeId,
            Activity = session.Activity,
            StartTime = session.StartTime,
            EndTime = endTime,
            Duration = endTime - session.StartTime
        };

        activityLog.Add(record);
        activeSessions.Remove(badgeId);

        SaveToExcel();

        return record;
    }

    // =====================================================
    // 🟢 END ALL (SHIFT END)
    // =====================================================
    public void EndAllSessions()
    {
        foreach (var session in activeSessions)
        {
            var endTime = DateTime.Now;

            activityLog.Add(new ActivityRecord
            {
                badgeId = session.Key,
                Activity = session.Value.Activity,
                StartTime = session.Value.StartTime,
                EndTime = endTime,
                Duration = endTime - session.Value.StartTime
            });
        }

        activeSessions.Clear();
        SaveToExcel();
    }

    // =====================================================
    // 🟢 SAVE TO DAILY EXCEL
    // =====================================================
    private void SaveToExcel()
    {
        var workbook = File.Exists(logFile)
            ? new XLWorkbook(logFile)
            : new XLWorkbook();

        var ws = workbook.Worksheets.Count > 0
            ? workbook.Worksheet(1)
            : workbook.AddWorksheet("ActivityLog");

        // headers
        if (ws.Cell(1, 1).IsEmpty())
        {
            ws.Cell(1, 1).Value = "BadgeID";
            ws.Cell(1, 2).Value = "Name"; // ✅ NEW
            ws.Cell(1, 3).Value = "Activity";
            ws.Cell(1, 4).Value = "StartTime";
            ws.Cell(1, 5).Value = "EndTime";
            ws.Cell(1, 6).Value = "Duration (Minutes)";
        }

        int row = ws.LastRowUsed()?.RowNumber() + 1 ?? 2;

        var record = activityLog.Last();
        string name = GetOperatorName(record.badgeId);

        ws.Cell(row, 1).Value = record.badgeId;
        ws.Cell(row, 2).Value = name; // ✅ NEW
        ws.Cell(row, 3).Value = record.Activity;
        ws.Cell(row, 4).Value = record.StartTime;
        ws.Cell(row, 5).Value = record.EndTime;
        ws.Cell(row, 6).Value = record.Duration.TotalMinutes;

        workbook.SaveAs(logFile);
    }
}