using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SeasonUI : MonoBehaviour
{
	[SerializeField]
	private GameManager.Season season;
	private Image image;
	private Vector3 targetSize = 1.2f * Vector3.one;
	private Color targetColor = Color.gray;

	private void Start()
	{
		image = GetComponent<Image>();
		OnSeasonChanged(GameManager.Season.Spring, GameManager.Instance.season);

	}
	private void OnEnable()
	{
		GameManager.OnSeasonChanged += OnSeasonChanged;
	}

	private void OnDisable()
	{
		GameManager.OnSeasonChanged -= OnSeasonChanged;
	}

	private void OnSeasonChanged(GameManager.Season oldSeason, GameManager.Season newSeason)
	{
		switch (newSeason)
		{
			case GameManager.Season.Spring:
				if (season == GameManager.Season.Spring)
				{
					targetColor = Color.white;
					targetSize = 1.2f * Vector3.one;
				}
				else
				{
					targetColor = Color.gray;
					targetSize = 0.8f * Vector3.one;
				}
				break;
			case GameManager.Season.Summer:
				if (season == GameManager.Season.Summer)
				{
					targetColor = Color.white;
					targetSize = 1.2f * Vector3.one;
				}
				else
				{
					targetColor = Color.gray;
					targetSize = 0.8f * Vector3.one;
				}
				break;
			case GameManager.Season.Autumn:
				if (season == GameManager.Season.Autumn)
				{
					targetColor = Color.white;
					targetSize = 1.2f * Vector3.one;
				}
				else
				{
					targetColor = Color.gray;
					targetSize = 0.8f * Vector3.one;
				}
				break;
			case GameManager.Season.Winter:
				if (season == GameManager.Season.Winter)
				{
					targetColor = Color.white;
					targetSize = 1.2f * Vector3.one;
				}
				else
				{
					targetColor = Color.gray;
					targetSize = 0.8f * Vector3.one;
				}
				break;
		}
	}
	// Update is called once per frame
	private void Update()
	{
		if (!GameManager.Instance.canSwap[(int)season])
		{
			targetColor = new Color(0, 0, 0, 0);
		}
		else
		{
			if (targetColor.a == 0)
			{
				targetColor = Color.gray;
			}
		}

		transform.localScale = Vector3.Lerp(transform.localScale, targetSize, 5f * Time.unscaledDeltaTime);
		image.color = Color.Lerp(image.color, targetColor, 5f * Time.unscaledDeltaTime);
	}
}
