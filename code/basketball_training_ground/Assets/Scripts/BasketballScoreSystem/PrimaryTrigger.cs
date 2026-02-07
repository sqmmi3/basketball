using UnityEngine;

[AddComponentMenu("BasketballScoreSystem/PrimaryTrigger")]
public class PrimaryTrigger : MonoBehaviour
{
    [Header("Hoop Setup")]
    public SecondaryTrigger secondaryTrigger;

    private void Start()
    {
        if (secondaryTrigger == null)
        {
            secondaryTrigger = GetComponentInChildren<SecondaryTrigger>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Basketball") && secondaryTrigger != null)
        {
            secondaryTrigger.ExpectedCollider(other);
        }
    }
}
