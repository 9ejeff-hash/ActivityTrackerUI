using System;

public class ActivityRecord
{
    public string badgeId {  get; set; }
    public string Activity {  get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public TimeSpan Duration => EndTime - StartTime;

}
public class ActiveSession
{
    public string badgeId { get; set; }
    public string Activity { get; set; }
    public DateTime StartTime { get; set; }
}