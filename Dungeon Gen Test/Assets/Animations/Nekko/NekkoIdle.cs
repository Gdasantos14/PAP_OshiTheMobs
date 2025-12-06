using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NekkoIdle : StateMachineBehaviour
{
    private bool attack = false;
    private bool notAttacking = true;
    private float startTime;
    private GameObject player;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player");
        startTime = Time.time;
        attack = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (Mathf.Abs(player.transform.position.x - animator.transform.position.x) < 560 && Mathf.Abs(player.transform.position.y - animator.transform.position.y) < 280)
        {

            if (Time.time - startTime >= 3f)
            {
                // Set the bool variable to true
                attack = true;
            }
            if (attack && notAttacking)
            {
                notAttacking = false;
                Atacar(animator, stateInfo, layerIndex);
                attack = false;
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        notAttacking = true;
        animator.ResetTrigger("spit");
        animator.ResetTrigger("think");
    }



    public void Atacar(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        int ataque = UnityEngine.Random.Range(1, 11);
        Debug.Log(ataque);
        if (ataque == 1)
        {
            animator.SetTrigger("think");
        }
        else
        {
            animator.SetTrigger("spit");
        }
    }

}
