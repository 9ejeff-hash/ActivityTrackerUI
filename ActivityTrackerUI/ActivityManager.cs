using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

public class ActivityManager
{
    public Dictionary<string, ActiveSession> activeSessions = new();
    public List<ActivityRecord> activityLog = new();

    private string logFile = "activityLog.xlsx";

    public ActivityManager()
    {
        LoadLog();
    }

    private void LoadLog()
    {
        if (!File.Exists(logFile)) return;

        using var workbook = new XLWorkbook(logFile);

        if (workbook.Worksheets.Count == 0) return;

        var ws = workbook.Worksheet(1);

        int row = 2;

        while (!ws.Cell(row, 1).IsEmpty())
        {
            try
            {
                var badge = ws.Cell(row, 1).GetString();
                var activity = ws.Cell(row, 3).GetString();

                // safer parsing (skip bad rows instead of corrupting data)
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
            catch
            {
                // skip bad rows silently (you can log later if needed)
            }

            row++;
        }
    }

    public void StartActivity(string badgeId, string activity)
    {
        activeSessions[badgeId] = new ActiveSession
        {
            Activity = activity,
            StartTime = DateTime.Now
        };
    }

    public ActivityRecord EndActivity(string badgeId)
    {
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

        SaveToExcel(); // ✅ persist immediately

        return record;
    }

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

        SaveToExcel(); // ✅ persist all
    }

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
            ws.Cell(1, 3).Value = "Activity";
            ws.Cell(1, 4).Value = "StartTime";
            ws.Cell(1, 5).Value = "EndTime";
            ws.Cell(1, 6).Value = "Duration (Minutes)";
        }

        int row = ws.LastRowUsed()?.RowNumber() + 1 ?? 2;

        var record = activityLog.Last();

        ws.Cell(row, 1).Value = record.badgeId;
        ws.Cell(row, 3).Value = record.Activity;
        ws.Cell(row, 4).Value = record.StartTime;
        ws.Cell(row, 5).Value = record.EndTime;
        ws.Cell(row, 6).Value = record.Duration.TotalMinutes;

        workbook.SaveAs(logFile);
    }
}