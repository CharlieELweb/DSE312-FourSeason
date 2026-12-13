using TMPro;
using UnityEngine;

public class IntroSkipHint : MonoBehaviour
{
	TextMeshProUGUI textMeshProUGUI;
	float delay = 5;
	float timer = 0;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		textMeshProUGUI = GetComponent<TextMeshProUGUI>();
	}

	// Update is called once per frame
	void Update()
	{
		if (GameManager.Instance.cutScenePlayed)
		{
			timer = delay;
			textMeshProUGUI.alpha = 0;
		}
		if (timer < delay)
		{
			timer += Time.deltaTime;
			return;
		}
		textMeshProUGUI.alpha = Mathf.MoveTowards(textMeshProUGUI.alpha, 0, Time.deltaTime);
	}
}
