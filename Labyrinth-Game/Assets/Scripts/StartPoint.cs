using UnityEngine;

public class StartPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerMovement player = collision.GetComponent<PlayerMovement>();

        if (player != null)
        {
            Debug.Log("You Enter the Level!");
        }
    }
}
