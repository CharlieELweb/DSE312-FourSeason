using UnityEngine;

public class IntroVideoCamera : MonoBehaviour
{
	CameraFollow cameraFollow;
	[SerializeField] float delay = 47;
	float timer = 0;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		cameraFollow = GetComponent<CameraFollow>();
		if (!GameManager.Instance.cutScenePlayed)
		{
			cameraFollow.offset = new Vector3(0, 100);
		}

	}

	// Update is called once per frame
	void Update()
	{
		if (InputManager.IsSkipPressed)
		{
			timer = delay;
			cameraFollow.offset.y = 0;
		}
		if (timer < delay)
		{
			timer += Time.deltaTime;
			return;
		}
		if (!GameManager.Instance.cutScenePlayed)
		{
			cameraFollow.offset.y = Mathf.Lerp(cameraFollow.offset.y, 0, Time.deltaTime * 0.2f);
		}
	}
}
