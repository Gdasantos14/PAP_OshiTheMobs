using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmeSprint : StateMachineBehaviour
{
    SpriteRenderer spriteRenderer;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        spriteRenderer = animator.GetComponent<SpriteRenderer>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            animator.SetTrigger("ShootUp");
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            animator.SetTrigger("ShootDown");
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            spriteRenderer.flipX = false;
            animator.SetTrigger("ShootNormal");
        }
        else
        {
            if (Input.GetKey(KeyCode.RightArrow))
            {
                spriteRenderer.flipX = true;
                animator.SetTrigger("ShootNormal");
            }

        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("ShootUp");
        animator.ResetTrigger("ShootDown");
        animator.ResetTrigger("ShootNormal");
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
