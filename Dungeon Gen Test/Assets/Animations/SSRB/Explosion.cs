using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class Explosion : StateMachineBehaviour
{
    BoxCollider boxCollider;
    Vector3 resizeCollider;
    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public async void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        boxCollider = animator.gameObject.GetComponent<BoxCollider>();
        resizeCollider.x = 102;
        resizeCollider.y = 102;
        resizeCollider.z = 1;
        boxCollider.size = resizeCollider;
        boxCollider.isTrigger = false;
        await Task.Delay(80);
        Destroy(animator.gameObject);
        animator.gameObject.SetActive(false);
    }
}
