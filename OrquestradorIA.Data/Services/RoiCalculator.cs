using System;

namespace OrquestradorIA.Data.Services;

public static class RoiCalculator
{
    public static string CalcularHorasPoupadas(int totalTokens)
    {
        // 1 token = 2 seconds of human work
        long totalSeconds = totalTokens * 2L;
        var timeSpan = TimeSpan.FromSeconds(totalSeconds);

        if (timeSpan.TotalHours >= 1)
        {
            return $"{(int)timeSpan.TotalHours}h {timeSpan.Minutes}m";
        }
        
        if (timeSpan.TotalMinutes >= 1)
        {
            return $"{timeSpan.Minutes}m {timeSpan.Seconds}s";
        }

        return $"{timeSpan.Seconds}s";
    }
}
