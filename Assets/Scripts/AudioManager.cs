using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Casino.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;

        private AudioSource _sfxSource;
        private AudioClip _lastClip;
        private int _lastClipFrame;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            _sfxSource = gameObject.AddComponent<AudioSource>();
            SceneManager.sceneLoaded += CheckForMenu;
        }

        public static void PlaySound(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
                return;

            if (instance == null)
            {
                // no manager when a level is opened directly in the editor
                AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
                return;
            }

            // the same clip stacking in a single frame only makes it louder
            if (instance._lastClip == clip && instance._lastClipFrame == Time.frameCount)
                return;

            instance._lastClip = clip;
            instance._lastClipFrame = Time.frameCount;
            instance._sfxSource.PlayOneShot(clip, volume);
        }

        private void OnDestroy()
        {
            if (instance == this)
                SceneManager.sceneLoaded -= CheckForMenu;
        }

        private void CheckForMenu(Scene scene, LoadSceneMode mode)
        {
            if(scene.buildIndex == 0)
                GetComponent<AudioSource>().Stop();
            else
            {
                if(!GetComponent<AudioSource>().isPlaying)
                    GetComponent<AudioSource>().Play();
            }
        }
    }
}
