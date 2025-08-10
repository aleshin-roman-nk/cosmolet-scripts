using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CameraFollowStarShip : MonoBehaviour
{
	[SerializeField] private Player  player;
	[SerializeField] private Transform shipPosition;
	//public Transform target; // The object the camera will follow
	public float positionSmoothTime = 0.3f; // Smooth time for position following
	public float rotationSmoothTime = 0.3f; // Smooth time for rotation following
	//public Vector3 offset = new Vector3(0, 5, -10); // Offset from the target
	public Vector3 offset;

	private Vector3 _velocity = Vector3.zero; // Used for smooth damp
	private Quaternion _currentRotation; // Current rotation of the camera
	private Quaternion _targetRotation; // Target rotation to follow

	private void Start()
	{
		offset = transform.position - shipPosition.position;
	}

	void Update()
	{
		if(player.ActiveShipTransform == null) return;
		
		var target = player.ActiveShipTransform;
		
		// Smoothly follow the target's position
		Vector3 targetPosition = target.position + target.TransformDirection(offset);
		transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, positionSmoothTime);

		// Calculate target rotation based on the target's rotation
		_targetRotation = Quaternion.Euler(target.eulerAngles);
		//_targetRotation = Quaternion.Euler(new Vector3(0, 0, target.eulerAngles.z));

		// Smoothly interpolate the camera's rotation towards the target rotation
		transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, rotationSmoothTime * Time.deltaTime);
	}

}
