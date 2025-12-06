using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetCharacter : MonoBehaviour
{
    [SerializeField] private AnimatorOverrideController[] overrideController;
    [SerializeField] private AnimatorOverrider overrider;

    public void Set(int value)
    {
        overrider.SetAnimations(overrideController[value]);
    }
}
