using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hazard : MonoBehaviour
{
    [Tooltip("Tag of the player object that will trigger this hazard.")]
    [SerializeField]
    string playerTag = "Player";

    [Tooltip("If true, reloads current scene when player hits hazard.")]
    [SerializeField]
    bool restartScene = true;

    [Tooltip("Delay before restart (seconds).")]
    [SerializeField]
    float restartDelay = 0.5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            StartCoroutine(HandlePlayerHit());
        Debug.Log("Hazard: Player hit the hazard!");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(playerTag))
            StartCoroutine(HandlePlayerHit());
        Debug.Log("Hazard: Player hit the hazard!");

    }

    IEnumerator HandlePlayerHit()
    {
        // place for particle/sound effects before restart
        yield return new WaitForSeconds(restartDelay);
        if (restartScene)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        else
            Debug.Log("Hazard: player hit — implement custom Game Over behavior.");
    }
}
