using FoxMai.Core.Types;
using Manager;
using UnityEngine;

namespace FoxMai.Core.Helpers;

public class PlayerPrefsStorage : IPersistentStorage
{
    private uint getPlayerId(uint playerOrId)
    {
        if (playerOrId is 0 or 1)
        {
            var userData = UserDataManager.Instance.GetUserData(playerOrId);
            return userData.AimeId.Value;
        }
        return playerOrId;
    }
    public float GetFloat(uint playerOrId, string key, float defaultValue)
    {
        return PlayerPrefs.GetFloat($"FoxMai{key}:{getPlayerId(playerOrId)}", defaultValue);
    }
    public void SetFloat(uint playerOrId, string key, float value)
    {
        PlayerPrefs.SetFloat($"FoxMai{key}:{getPlayerId(playerOrId)}", value);
        PlayerPrefs.Save();
    }
    public int GetInt(uint playerOrId, string key, int defaultValue)
    {
        return PlayerPrefs.GetInt($"FoxMai{key}:{getPlayerId(playerOrId)}", defaultValue);
    }
    public void SetInt(uint playerOrId, string key, int value)
    {
        PlayerPrefs.SetInt($"FoxMai{key}:{getPlayerId(playerOrId)}", value);
        PlayerPrefs.Save();
    }
    public string GetString(uint playerOrId, string key, string defaultValue)
    {
        return PlayerPrefs.GetString($"FoxMai{key}:{getPlayerId(playerOrId)}", defaultValue);
    }
    public void SetString(uint playerOrId, string key, string value)
    {
        PlayerPrefs.SetString($"FoxMai{key}:{getPlayerId(playerOrId)}", value);
        PlayerPrefs.Save();
    }
}