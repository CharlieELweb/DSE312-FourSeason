
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RandomLight : MonoBehaviour
{
	Light2D light2D;
	float speed = 2f;
	float t = 0;
	float rand;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		rand = Random.Range(-100.0f, 100.0f);
		light2D = GetComponent<Light2D>();
	}

	// Update is called once per frame
	void Update()
	{
		light2D.intensity = 0.5f + 0.3f * Mathf.PerlinNoise(t * speed, rand);
		t += Time.deltaTime;
	}
}
