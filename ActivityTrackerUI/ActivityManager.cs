
using System;
using System.Collections.Generic;
using System.IO;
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
                // Safe Data Parsing 
                DateTime start = ws.Cell(row, 4).TryGetValue<DateTime>(out var s) ? s : DateTime.Now;
                DateTime end = ws.Cell(row, 5).TryGetValue<DateTime>(out var e) ? e : DateTime.Now;

                activityLog.Add(new ActivityRecord
                {
                    badgeId = badge,
                    Activity = activity,
                    StartTime = start,
                    EndTime = end
                });
            }
            catch
            {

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

        var record = new ActivityRecord
        {
            badgeId = badgeId,
            Activity = session.Activity,
            StartTime = session.StartTime,
            EndTime = DateTime.Now
        };

        activityLog.Add(record);
        activeSessions.Remove(badgeId);

       // SaveToExcel();

        return record;
    }

    public void EndAllSessions()
    {
        foreach (var session in activeSessions)
        {
            activityLog.Add(new ActivityRecord
            {
                badgeId = session.Key,
                Activity = session.Value.Activity,
                StartTime = session.Value.StartTime,
                EndTime = DateTime.Now
            });
        }

        activeSessions.Clear();
      //  SaveToExcel();
    }

    private void SaveToExcel()
    {
        var workbook = File.Exists(logFile)
            ? new XLWorkbook(logFile)
            : new XLWorkbook();

        var ws = workbook.Worksheets.Count > 0
            ? workbook.Worksheet(1)
            : workbook.AddWorksheet("ActivityLog");

        if (ws.Cell(1, 1).IsEmpty())
        {
            ws.Cell(1, 1).Value = "BadgeID";
            ws.Cell(1, 3).Value = "Activity";
            ws.Cell(1, 4).Value = "StartTime";
            ws.Cell(1, 5).Value = "EndTime";
            ws.Cell(1, 6).Value = "Duration";
        }

        int row = ws.LastRowUsed()?.RowNumber() + 1 ?? 2;

        var record = activityLog.Last();
        {
            ws.Cell(row, 1).Value = record.badgeId;
            ws.Cell(row, 3).Value = record.Activity;
            ws.Cell(row, 4).Value = record.StartTime;
            ws.Cell(row, 5).Value = record.EndTime;
            ws.Cell(row, 6).Value = record.Duration.TotalMinutes;
            row++;
        }

        workbook.SaveAs(logFile);
    }
}