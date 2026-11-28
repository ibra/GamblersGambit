using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Casino.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;
        
        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += CheckForMenu;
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
