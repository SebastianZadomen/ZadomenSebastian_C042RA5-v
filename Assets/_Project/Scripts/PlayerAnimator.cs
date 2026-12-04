using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement movement;
    private PlayerDeath death;
    private float speedSmoothTime = 0.1f;
    /*void Update()
    {
        animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
        animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
        
    }
    private void OnEnable()
    {
        movement.JumpStarted += OnJumoStarted;
        death.Died += OnDied;

    }
    private void OnDisable()
    {
        movement.JumpStarted -= OnJumpStarted;
		death.Died -= OnDied;
	}
    */
    
}
