using UnityEngine;

public class PlayerBoundsCheck : MonoBehaviour
{
    private void OnTriggerExit(Collider other) //Destroy player and end game if they fall
    {
        if(other.gameObject.tag == "Bounds")
        {
            Destroy(gameObject);
            GameOverManager.Instance.GameOver();
        }
    }
}
