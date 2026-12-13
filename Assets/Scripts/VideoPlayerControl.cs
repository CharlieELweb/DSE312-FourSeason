using UnityEngine;
using UnityEngine.Video;

public class VideoPlayerControl : MonoBehaviour
{
	float delay = 1;
	float timer = 0;
	VideoPlayer videoPlayer;
	bool skiped = false;
	bool played = false;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		videoPlayer = GetComponent<VideoPlayer>();
		videoPlayer.Play();
		videoPlayer.Pause();

	}

	// Update is called once per frame
	void Update()
	{
		if (InputManager.IsSkipPressed || GameManager.Instance.cutScenePlayed)
		{
			if (videoPlayer.isPlaying)
			{
				videoPlayer.Stop();
				skiped = true;
			}


		}
		if (skiped)
		{
			if (!videoPlayer.isPaused)
			{
				videoPlayer.Pause();
			}
			return;
		}
		if (timer < delay)
		{
			timer += Time.deltaTime;
			return;
		}
		if (videoPlayer.isPaused && !played)
		{
			videoPlayer.Play();
			played = true;
		}
	}
}
