using UnityEngine;

public class ScoreSystem : MonoBehaviour
{

    public ParticleSystem explosion;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            explosion.Play();
            Destroy(other.gameObject);
            ScoreManager.Instance.UpdateScore(other.gameObject.GetComponent<EnemyBehaviour>().pointValue);
        }
    }
}
