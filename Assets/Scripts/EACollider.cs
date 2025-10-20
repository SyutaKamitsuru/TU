using UnityEngine;

public class EACollider : MonoBehaviour
{
    private EATrigger parentTrigger;

    void Start()
    {
        parentTrigger = GetComponentInParent<EATrigger>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            parentTrigger.AddPlayer(other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            parentTrigger.RemovePlayer(other.gameObject);
        }
    }
}
