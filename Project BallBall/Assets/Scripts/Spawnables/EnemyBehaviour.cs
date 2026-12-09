using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyBehaviour : MonoBehaviour
{
    public NavMeshAgent agent;

    private GameObject player;

    private bool isHit = false;

    private Rigidbody rb;

    [Header("ENEMY VALUE")]
    [field: SerializeField] public int pointValue {get; set;}
    [SerializeField] private float moveSpeed;
    [field: SerializeField] public float launchForce {get; set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CheckForRush();
        
        rb = GetComponent<Rigidbody>();
        TogglePhysics(false);
        player = GameObject.FindWithTag("Player");
    }

    void CheckForRush() //if rush mode is active, increase several enemy values
    {
        if(RushModeManager.Instance.isRushActive == true)
        {
            pointValue *= RushModeManager.Instance.pointMultiplier;
            moveSpeed *= RushModeManager.Instance.enemySpeedMultiplier;
            launchForce *= RushModeManager.Instance.enemyLaunchMultiplier;
        }
    }

    // Update is called once per frame
    void Update()
    {
        CheckEnemyHit();

        agent.speed = moveSpeed;
    }

    public void TogglePhysics(bool isPhysics) //Toggle NavMesh on, RB off and vice versa
    {
        if(isPhysics == true)
        {
            agent.enabled = false;
            rb = gameObject.AddComponent<Rigidbody>();
        }
        else
        {
            Destroy(rb);
            agent.enabled = true;
        }
    }

    void CheckEnemyHit()
    {
        if(!isHit)
        {
            MoveEnemyToPlayer();
        }
    }

    void MoveEnemyToPlayer()
    {
        if(agent.enabled)
        {
            agent.SetDestination(player.transform.position);
        }
    }

    public void HitEnemy(float stun)
    {
        if(isHit == false)
        {
            isHit = true;
            TogglePhysics(true);
            StartCoroutine(StunEnemy(stun));
        }
    }

    IEnumerator StunEnemy(float stun)
    {
        Debug.Log("Stunning Enemy...");
        yield return new WaitForSeconds(stun);
        isHit = false;
        TogglePhysics(false);
    }

    private void OnTriggerExit(Collider other) //Destroy enemies if they leave bounds
    {
        if(other.gameObject.tag == "Bounds")
        {
            Destroy(gameObject);
        }
    }
}
