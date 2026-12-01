using System;
using UnityEngine;

public class IntroCamera : MonoBehaviour
{
	[SerializeField] float speed = 10f;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{
		transform.position += Vector3.right * speed * Time.deltaTime;
	}
}
