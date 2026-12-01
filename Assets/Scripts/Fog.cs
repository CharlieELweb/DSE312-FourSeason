using System;
using Unity.VisualScripting;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

public class Fog : MonoBehaviour
{


	[Serializable]
	private struct FogColor
	{
		public Color color;
		public float alpha;
		public Vector2 speed;
		public float intensity;
	}

	[SerializeField]
	private FogColor spring, summer, autumn, winter;
	private Color color;
	private float alpha;
	private Vector2 speed;
	private Color targetColor;
	private float targetAlpha;
	private Vector2 targetSpeed;
	private Material material;
	private SpriteRenderer spriteRenderer;
	private void Start()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
		material = spriteRenderer.material;
		OnSeasonChanged(GameManager.Season.Spring, GameManager.Instance.season);
		color = targetColor;
		alpha = targetAlpha;
		speed = targetSpeed;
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
				targetColor = spring.color;
				targetAlpha = spring.alpha;
				targetSpeed = spring.speed;
				targetColor = new Color(
					targetColor.r * spring.intensity,
					targetColor.g * spring.intensity,
					targetColor.b * spring.intensity,
					targetColor.a
				);
				break;
			case GameManager.Season.Summer:
				targetColor = summer.color;
				targetAlpha = summer.alpha;
				targetSpeed = summer.speed;
				targetColor = new Color(
					targetColor.r * summer.intensity,
					targetColor.g * summer.intensity,
					targetColor.b * summer.intensity,
					targetColor.a
				);
				break;
			case GameManager.Season.Autumn:
				targetColor = autumn.color;
				targetAlpha = autumn.alpha;
				targetSpeed = autumn.speed;
				targetColor = new Color(
					targetColor.r * autumn.intensity,
					targetColor.g * autumn.intensity,
					targetColor.b * autumn.intensity,
					targetColor.a
				);
				break;
			case GameManager.Season.Winter:
				targetColor = winter.color;
				targetAlpha = winter.alpha;
				targetSpeed = winter.speed;
				targetColor = new Color(
					targetColor.r * winter.intensity,
					targetColor.g * winter.intensity,
					targetColor.b * winter.intensity,
					targetColor.a
				);
				break;
		}
	}
	void Update()
	{
		material.SetColor(Shader.PropertyToID("_Color"), color);
		material.SetFloat(Shader.PropertyToID("_Alpha"), alpha);
		material.SetVector(Shader.PropertyToID("_FogSpeed"), speed);
		color = Color.Lerp(color, targetColor, 5 * Time.deltaTime);
		alpha = Mathf.Lerp(alpha, targetAlpha, 5 * Time.deltaTime);
		speed = Vector2.Lerp(speed, targetSpeed, 5 * Time.deltaTime);
	}
}
