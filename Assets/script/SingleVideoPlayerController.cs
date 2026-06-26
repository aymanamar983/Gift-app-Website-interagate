using System;
using UnityEngine;
using UnityEngine.Video;

public class SingleVideoPlayerController : MonoBehaviour
{
    public static SingleVideoPlayerController InsanceVid;
    public VideoPlayer videoPlayer; // Single VideoPlayer to handle video playback
    public VideoClip[] videoClips; // Array of video clips to choose from
    public GameObject vidPlayer;
    public RenderTexture conflitRender;
    public AudioSource winnAudio;


    void Awake()
    {
        InsanceVid = this;
    }

    void Start()
    {
        // Ensure there are video clips assigned
        if (videoClips.Length == 0)
        {
            Debug.LogError("No video clips assigned.");
            return;
        }

        // Add listener to handle video finish
        videoPlayer.loopPointReached += HandleVideoFinished;

        // Play the first video initially
        //PlayVideo(0);
        vidPlayer.SetActive(false);
        winnAudio.Stop();
    }

    // Method to play a video at a specific index
    public void PlayVideo(int index)
    {
        vidPlayer.SetActive (true);
        if (index >= 0 && index < videoClips.Length)
        {
            videoPlayer.clip = videoClips[index]; // Assign the selected video clip to the VideoPlayer
            videoPlayer.Play(); // Play the selected video
            winnAudio.Play();
            Debug.Log($"Playing Video at index {index}");
        }
        else
        {
            Debug.LogWarning("Invalid video index.");
        }
    }

    // Event handler for when the video finishes playing
    private void HandleVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video has finished playing.");
        winnAudio.Stop();
        
        conflitRender.Release();
        // Optionally, you can play the next video or stop the video.
        // Example: Play the next video in the list (if any)
        //int nextVideoIndex = (Array.IndexOf(videoClips, vp.clip) + 1) % videoClips.Length; // Loop through videos
        //PlayVideo(nextVideoIndex);
    }

    // Method to stop the video playback
    public void StopVideo()
    {
        vidPlayer.SetActive(false);
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Stop(); // Stop video playback
            Debug.Log("Video stopped.");
            //vidPlayer.SetActive(false);
        }
        else
        {
            Debug.Log("No video is currently playing.");
        }
    }

    public void PlayVidOne()
    {
        //vidPlayer.SetActive(true);
        PlayVideo(0);
    }

    public void PlayVidTwo()
    {
        PlayVideo(1);
    }
    public void PlayVidThree()
    {
        PlayVideo(2);
    }
    public void PlayVidFour()
    {
        PlayVideo(3);
    }
    public void PlayVidFive()
    {
        PlayVideo(4);
    }
    public void PlayVidSix()
    {
        PlayVideo(5);
    }
    public void PlayVidSeven()
    {
        PlayVideo(6);
    }
    public void PlayVidEight()
    {
        PlayVideo(7);
    }
    public void PlayVidNinth()
    {
        PlayVideo(8);
    }
    public void PlayVidTenth()
    {
        PlayVideo(9);
    }
    public void PlayVidElevth()
    {
        PlayVideo(10);
    }
    public void PlayVidTwel()
    {
        PlayVideo(11);
    }
    public void PlayVidThirteen()
    {
        PlayVideo(12);
    }
    public void PlayVidFourteen()
    {
        PlayVideo(13);
    }
    public void PlayVidFifteen()
    {
        PlayVideo(14);
    }
    public void PlayVidSixteen()
    {
        PlayVideo(15);
    }
    public void PlayVidSeventeen()
    {
        PlayVideo(16);
    }
    public void PlayVidEighteen()
    {
        PlayVideo(17);
    }
    public void PlayVidNinthteen()
    {
        PlayVideo(18);
    }
    public void PlayVidTwenteen()
    {
        PlayVideo(19);
    }

    
}
