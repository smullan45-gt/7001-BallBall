using UnityEngine;

public class PlayerBoundsCheck : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Bounds")
        {
            Destroy(gameObject);
            GameOverManager.Instance.GameOver();
        }
    }
}
