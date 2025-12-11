using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPoint : MonoBehaviour
{
    [Tooltip("Tag of player that completes the level.")]
    [SerializeField]
    string playerTag = "Player";

    [Tooltip("Delay before loading the next scene (seconds).")]
    [SerializeField]
    float loadDelay = 0.5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            StartCoroutine(HandleReached());
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(playerTag))
            StartCoroutine(HandleReached());
    }

    IEnumerator HandleReached()
    {
        // optional: play animation or sound
        yield return new WaitForSeconds(loadDelay);
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            Debug.Log("EndPoint: No next scene in Build Settings. Add scenes or handle end-of-game.");
    }
}
