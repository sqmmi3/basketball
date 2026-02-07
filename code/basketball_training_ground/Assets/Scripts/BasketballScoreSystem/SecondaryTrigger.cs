using UnityEngine;

[AddComponentMenu("BasketballScoreSystem/SecondaryTrigger")]
public class SecondaryTrigger : MonoBehaviour
{
    private Collider expectedCollider;
    private float resetTimer = 0f;

    public void ExpectedCollider(Collider collider)
    {
        expectedCollider = collider;
        resetTimer = 3.0f;
    }

    private void Update()
    {
        if (resetTimer > 0)
        {
            resetTimer -= Time.deltaTime;
            if (resetTimer <= 0) expectedCollider = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == expectedCollider)
        {
            if (ScoreKeeper.Instance != null)
            {
                ScoreKeeper.Instance.IncrementScore(1);
            }
            expectedCollider = null;
        }
    }
}
