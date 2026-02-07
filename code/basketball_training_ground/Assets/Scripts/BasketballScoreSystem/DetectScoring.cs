using UnityEngine;

[AddComponentMenu("BasketballScoreSystem/DetectScoring")]
public class DetectScoring : MonoBehaviour
{
    public int scorePerHit = 1;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Basketball") && ScoreKeeper.Instance != null)
        {
            ScoreKeeper.Instance.IncrementScore(scorePerHit);
        }
    }
}
