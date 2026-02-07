using TMPro;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("BasketballScoreSystem/ScoreDisplayer")]
public class ScoreDisplayer : MonoBehaviour
{
    private Text legacyText;
    private TextMeshProUGUI tmpText;
    private ScoreKeeper subscribedInstance;

    private void Start()
    {
        legacyText = GetComponent<Text>();
        tmpText = GetComponent<TextMeshProUGUI>();

        if (ScoreKeeper.Instance != null)
        {
            subscribedInstance = ScoreKeeper.Instance;
            subscribedInstance.OnScoreChanged += UpdateDisplay;
            UpdateDisplay(subscribedInstance.score);
        }
    }

    private void UpdateDisplay(int newScore)
    {
        string scoreStr = "Score: " + newScore.ToString();

        if (legacyText != null) legacyText.text = scoreStr;
        if (tmpText != null) tmpText.text = scoreStr;
    }

    private void OnDestroy()
    {
        if (subscribedInstance != null)
        {
            subscribedInstance.OnScoreChanged -= UpdateDisplay;
            subscribedInstance = null;
        }
    }
}
