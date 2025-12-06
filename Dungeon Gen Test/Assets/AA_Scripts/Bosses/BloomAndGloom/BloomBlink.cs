using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloomBlink : StateMachineBehaviour
{
    //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        GameObject parentObject = animator.transform.parent.gameObject;
        GameObject player;
        player = GameObject.FindGameObjectWithTag("Player");
        float blinkDistance = 30f;
        Vector3 blinkDirection = (player.transform.position - animator.transform.position).normalized;
        parentObject.transform.position += blinkDirection * blinkDistance;
    }

}
