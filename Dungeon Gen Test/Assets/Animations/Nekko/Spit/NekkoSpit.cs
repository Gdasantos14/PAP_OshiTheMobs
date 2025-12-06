using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class NekkoSpit : StateMachineBehaviour
{
    public GameObject carrotPrefab;
    private GameObject player;
    public float circleSpeed = 20000f;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public async void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        for (int i = 0; i < 5; i++)
        {
            if (animator == null)
            {
                break;
            }
            player = GameObject.FindGameObjectWithTag("Player");
            Vector3 direction = (player.transform.position - animator.gameObject.transform.position).normalized;
            Vector3 movement = direction * circleSpeed;
            //Vector3 movement = new Vector3(40f, 40f, 0f);
            Vector3 spawnPosition = animator.gameObject.transform.position;
            spawnPosition.z = 0f; // Set the z position to 0
            GameObject newCarrot = Instantiate(carrotPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
            Rigidbody carrotRigidbody = newCarrot.GetComponent<Rigidbody>();
            carrotRigidbody.velocity = movement * circleSpeed * 40;
            await Task.Delay(400);
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}
}
