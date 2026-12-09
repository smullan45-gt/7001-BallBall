using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    public float batForce = 100.0f;
    public float launchAngleY = 3.0f;
    public float stunTime = 3.0f;

    private GameObject character;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        character = GameObject.Find("Face");
    }

    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Enemy" && gameObject.tag == "Bat")
        {
            Debug.Log("THWACK!");
            other.gameObject.GetComponent<EnemyBehaviour>().HitEnemy(stunTime); //stun enemy
            Vector3 playerDirection = character.transform.forward; //set launch direction
            playerDirection.y = launchAngleY; //add Y launch angle
            other.gameObject.GetComponent<Rigidbody>().AddForce(playerDirection * batForce, ForceMode.Impulse);
        }
    }
}
