using UnityEngine;

public class Papeles : MonoBehaviour
{
    [SerializeField] private Transform personaje;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (personaje == null)
        {
            Debug.LogError("Assign the character Transform to Papeles.", this);
            enabled = false;
            return;
        }

        if (other.transform == personaje || other.transform.IsChildOf(personaje))
        {
            Destroy(gameObject);
        }
    }
}
