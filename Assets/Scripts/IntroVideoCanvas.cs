using Unity.VisualScripting;
using UnityEngine;

public class IntroVideoCanvas : MonoBehaviour
{
	[SerializeField] private float waitTime = 47.5f;
	[SerializeField] private float targetAlpha = 0f;
	CanvasGroup canvasGroup;
	float timer;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
	}

	// Update is called once per frame
	void Update()
	{
		if (InputManager.IsSkipPressed || GameManager.Instance.cutScenePlayed)
		{
			timer = waitTime;
		}
		if (timer < waitTime)
		{
			timer += Time.deltaTime;
			return;
		}

		canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, Time.deltaTime);

	}
}
