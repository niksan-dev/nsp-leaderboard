using UnityEngine;

public class LeaderboardManager
{
    public static void Log(string eventName)
    {
        Debug.Log($"Leaderboard Event: {eventName}");
    }
}