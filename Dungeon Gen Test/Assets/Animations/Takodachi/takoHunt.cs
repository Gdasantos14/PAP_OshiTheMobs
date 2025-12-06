using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;



public class takoHunt : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    public float attackRange = 34f;

    GameObject player;
    Rigidbody rb;
    bool canDamage;
    private NavMeshAgent enemyAI;

    //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        GameObject parentObject = animator.transform.parent.gameObject;
        player = GameObject.FindGameObjectWithTag("Player");
        rb = parentObject.GetComponent<Rigidbody>();
        enemyAI = parentObject.GetComponent<NavMeshAgent>();
    }

    //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        GameObject parentObject = animator.transform.gameObject;
        enemyAI.SetDestination(player.transform.position);
        Vector2 playerVec = new Vector2(player.transform.position.x, player.transform.position.y);
        Vector2 bossVec = new Vector2(rb.position.x, rb.position.y);
    }

}
