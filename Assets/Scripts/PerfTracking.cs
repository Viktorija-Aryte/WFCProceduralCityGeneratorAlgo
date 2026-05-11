using UnityEngine;
using UnityEngine;
using System.Diagnostics;
public class PerfTracking : MonoBehaviour
{
    public float totalExecutionTime;
    public int totalObjects;
    public long peakMemoryBytes;
    public float objectsPerSecond;
    public float avgTimePerObject;

    public void Calculate()
    {
        if (totalExecutionTime > 0)
        {
            objectsPerSecond = totalObjects / totalExecutionTime;
            avgTimePerObject = totalExecutionTime / totalObjects;
        }
    }

    public string GetFormattedReport()
    {
        return $@"
╔══════════════════════════════════════╗
║     PERFORMANCE METRICS REPORT       ║
╠══════════════════════════════════════╣
║ Total Execution Time: {totalExecutionTime:F3} seconds
║ Total Objects: {totalObjects}
║ Peak Memory: {FormatBytes(peakMemoryBytes)}
║ Objects/Second: {objectsPerSecond:F2}
║ Avg Time/Object: {avgTimePerObject * 1000:F3} ms
╚══════════════════════════════════════╝";
    }

    private string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:F2} {sizes[order]}";
    }
}
