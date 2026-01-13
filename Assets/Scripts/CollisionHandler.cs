using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip collisionSound;
    [SerializeField] AudioClip finishSound;
    [SerializeField] ParticleSystem collisionParticles;
    [SerializeField] ParticleSystem successParticles;

    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidible = true;

    private void Start() {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update() {
        RespondToDebugKeys();
    }

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame && Keyboard.current.ctrlKey.isPressed){
            Debug.Log("Loading next level...");
            LoadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame && Keyboard.current.ctrlKey.isPressed){
            isCollidible = !isCollidible;
            Debug.Log("Toggled collision to " + isCollidible);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if(!isControllable || !isCollidible) { return; }

        switch(other.gameObject.tag)
        {
            case "Friendly":
                break;
            case "Fuel":
                break;
            case "Finish":
                StartSuccessSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    private void StartSuccessSequence()
    {
        GetComponent<Movement>().enabled = false;
        isControllable = false;
        Invoke("LoadNextLevel", levelLoadDelay);
        successParticles.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(finishSound);
    }

    private void StartCrashSequence()
    {
        GetComponent<Movement>().enabled = false;
        isControllable = false;
        Invoke("ReloadLevel", levelLoadDelay);
        collisionParticles.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(collisionSound);
    }

    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }

    void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if(nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }
        SceneManager.LoadScene(nextScene);
    }
}
