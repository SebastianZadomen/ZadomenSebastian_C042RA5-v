using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	/*
    [SerializeField]private float walkSpeed = 2f;
	[SerializeField]private float runSpeed = 3f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 1f;
	[SerializeField] private float crouchHeight = 2f;
	[SerializeField] private bool IsCrouching; 
    private CharacterController controller;
	[SerializeField] private float standingHeight;
    private  PlayerInputHandler input;
    private Camera camera;
	[SerializeField] private float jumpTimer;
	[SerializeField] private float verticalVelocity;
	[SerializeField] private float jumpHeight;
	[SerializeField] private float gravity;
	[SerializeField] private float jumpDelay;
	[SerializeField] private Vector2 moveDirection;
	[SerializeField] private float targetSpeed;
	private void OnEnable()
	{
		input.JumpPressed += OnJumpPressed;
		input.CrounchPressed += OnCrouchPressed;

	}
	private void OnDisable()
	{
		input.JumpPressed -= OnJumpPressed;
		input.CrounchPressed -= OnCrouchPressed;
	}
	void Start()
    {
        
    }
	
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }
	private float GetTargetSpeed()
	{
		if (IsCrouching) return crouchSpeed;
		if (input.SprintHeld) return runSpeed;
		return walkSpeed;
	}

	private void OnCrouchPressed()
	{
		if (!controller.isGrounded) return;
		IsCrouching = !IsCrouching;
		float newHeight = IsCrouching ? crouchHeight : standingHeight;
		controller.height = newHeight;
		controller.center = new Vector3(0f, newHeight / 2f, 0f);
	}

	private Vector3 GetMoveDirection()
	{
        Transform cameraTransform = camera.GetComponent<Transform>();
		Vector2 inputValue = input.MoveInput;

		// Només la part horitzontal de la càmera
		Vector3 forward = cameraTransform.forward;
		forward.y = 0f;
		forward.Normalize();
		Vector3 right = cameraTransform.right;
		right.y = 0f;
		right.Normalize();

		Vector3 direction = forward * inputValue.y + right * inputValue.x;
		return Vector3.ClampMagnitude(direction, 1f);
	}
	private void OnJumpPressed()
	{  
		if (!controller.isGrounded || IsCrouching || jumpTimer >= 0f) return;
		jumpTimer = jumpDelay;
		//JumpPressed?.Invoke();
	}
	private void ApplyGravity()
	{
		if (controller.isGrounded && verticalVelocity < 0f)
			verticalVelocity = -2f;

		verticalVelocity += gravity * Time.deltaTime;
	}

	private void UpdateJumpPreparation()
	{  
		if (jumpTimer < 0f) return;
		jumpTimer -= Time.deltaTime;
		if (jumpTimer < 0f)             
			verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
	}

	void Update()
    {
		Vector3 velocity = moveDirection * targetSpeed;
		velocity.y = verticalVelocity;
		controller.Move(velocity * Time.deltaTime);

	}
	//aplicar gravedad una funcion llamada applyGravity() verticalVelocity += gravity * timeDeltatime
	//En unpdate
	//oncrounchpressed() un if que conpruebe si esta pisando el suelo si es falso return vacion , fuera de esto isCrounchin =!iscrouchn
	//getMoveDiretion() forward vector 3 y inputcalue vector que llame a inputMoveInput, forward.y = 0f; foward.normalized(); vector3 right = cameraTransform.right;
	//right.y = 0f; right.normalize(); vector3 direction = forward * inputvaluie.y + right * inputvalue.x
	//return direction.normalize antes hacer un clamp de direction , 1f;
	//rotateTowrds(vector3 direction) un if comprobando que direction no sea igual a vector3.zero si es igual return vacio fuera un quaternion con targetRotation = quaeternion.lookrotation(diretion);
	//transform.rotation = quaternion.slerp(transform.rotation , targetRotation, rotationSpeed * timedeltatime)
	//jumpreesed() si es islanding controller.isgroundes , iscrouchin y jumptimmer >= 0 return vacio fuera jumptimer = jumpdelay(); y invocamos jumpStarted?.Invoke();
	//updateJumpPreparation if(jumpTimer < 0f) return vacio ; jumptimer -= Time.deltatime , ifjumptimer < 0 verticalvelocity = Mathf.Sqrt(jumpHeight * -2f * gravity)< 
	//movimiento , que se mueve dependiendo de la camara 
	*/

}
