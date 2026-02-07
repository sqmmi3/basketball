using System;
using UnityEngine;

[AddComponentMenu("BasketballScoreSystem/ScoreKeeper")]
public class ScoreKeeper : MonoBehaviour
{
    public static ScoreKeeper Instance { get; private set; }

    [Header("Score Data")]
    public int score = 0;

    public Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            DestroyImmediate(gameObject); 
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void IncrementScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
