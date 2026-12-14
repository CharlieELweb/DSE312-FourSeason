using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;

public class SeasonPower : MonoBehaviour
{
	private bool hide = false;
	private bool showHint = false;
	private SpriteRenderer spriteRenderer;

	[SerializeField] private GameManager.Season season;

	private float targetAlpha = 1f;
	private bool collected = false;

	void Start()
	{
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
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
		if (!showHint)
		{
			return;
		}
		switch (newSeason)
		{
			case GameManager.Season.Spring:
				if (season == GameManager.Season.Spring)
				{
					GameManager.Instance.textHint.Hide();
					Destroy(gameObject);
				}
				break;
			case GameManager.Season.Summer:
				if (season == GameManager.Season.Summer)
				{
					GameManager.Instance.textHint.Hide();
					Destroy(gameObject);
				}
				break;
			case GameManager.Season.Autumn:
				if (season == GameManager.Season.Autumn)
				{
					GameManager.Instance.textHint.Hide();
					Destroy(gameObject);
				}
				break;
			case GameManager.Season.Winter:
				if (season == GameManager.Season.Winter)
				{
					GameManager.Instance.textHint.Hide();
					Destroy(gameObject);
				}
				break;
		}
	}

	void OnTriggerEnter2D(Collider2D collision)
	{
		if (collected)
		{
			return;
		}
		if (collision.gameObject.CompareTag("Player"))
		{
			collected = true;
			StartCoroutine(ShowHint());
		}
	}
	IEnumerator ShowHint()
	{
		string seasonText = "";
		switch (season)
		{
			case GameManager.Season.Spring:
				seasonText = "Spring";
				break;
			case GameManager.Season.Summer:
				seasonText = "Summer";
				break;
			case GameManager.Season.Autumn:
				seasonText = "Autumn";
				break;
			case GameManager.Season.Winter:
				seasonText = "Winter";
				break;
		}
		GameManager.Instance.pause = true;
		GameManager.Instance.textHint.ShowInSecond("You collected the [Power of " + seasonText + "]", 3);
		GameManager.Instance.showSeasonGroup = true;

		yield return new WaitForSeconds(1.5f);
		GameManager.Instance.canSwap[(int)season] = true;
		hide = true;
		yield return new WaitForSeconds(1.5f);
		GameManager.Instance.pause = false;
		GameManager.Instance.showSeasonGroup = false;
		showHint = true;
		GameManager.Instance.textHint.Show("Left Shift: Change Season");
	}
	void Update()
	{
		spriteRenderer.color = Color.Lerp(spriteRenderer.color, new Color(1, 1, 1, targetAlpha), 10 * Time.deltaTime);
		if (hide)
		{
			targetAlpha = 0;

		}
		if (showHint)
		{

			if (InputManager.IsChangePressed)
			{
				switch (season)
				{
					case GameManager.Season.Spring:
						GameManager.Instance.textHint.textMeshProUGUI.text = "Arrow Up: Change Season";
						break;
					case GameManager.Season.Summer:
						GameManager.Instance.textHint.textMeshProUGUI.text = "Arrow Right: Change Season";
						break;
					case GameManager.Season.Autumn:
						GameManager.Instance.textHint.textMeshProUGUI.text = "Arrow Down: Change Season";
						break;
					case GameManager.Season.Winter:
						GameManager.Instance.textHint.textMeshProUGUI.text = "Arrow Left: Change Season";
						break;
				}

			}
			else
			{
				GameManager.Instance.textHint.textMeshProUGUI.text = "Left Shift: Change Season";
			}


		}
	}
}
