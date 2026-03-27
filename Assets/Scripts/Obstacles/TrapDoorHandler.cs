using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapDoorHandler : MonoBehaviour
{
    [SerializeField] Animator Anim;

    public float openDuration = 0.5f;
    public float minTimeBeforeNextOpen = 1.0f;
    public float maxTimeBeforeNextOpen = 3.0f;

    public float AnimationSpeed = 1f;
    private bool isOpen = false;
    private float AnimDuration;
    void Start()
    {
        StartCoroutine(TrapDoorRoutine());
        SetAnimationSpeed();
    }

    IEnumerator TrapDoorRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTimeBeforeNextOpen, maxTimeBeforeNextOpen));
            CalculateTime();

            OpenDoor();

            yield return new WaitForSeconds(AnimDuration);

            yield return new WaitForSeconds(openDuration);

            CloseDoor();

            yield return new WaitForSeconds(AnimDuration);

        }
    }

    void OpenDoor()
    {
        Anim.SetTrigger("Open");
        isOpen = true;
    }

    void CloseDoor()
    {
        Anim.SetTrigger("Close");
        isOpen = false;
    }
    void CalculateTime()
    {
        if (AnimationSpeed >= 1) { AnimDuration = Anim.runtimeAnimatorController.animationClips[0].length * AnimationSpeed; }
        else { AnimDuration = Anim.runtimeAnimatorController.animationClips[0].length / AnimationSpeed; }
    }
    void SetAnimationSpeed() { Anim.SetFloat("Speed", AnimationSpeed); }
}
