using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            Destroy(other.gameObject);
            ScoreManager.Instance.UpdateScore(other.gameObject.GetComponent<EnemyBehaviour>().pointValue);
        }
    }
}
