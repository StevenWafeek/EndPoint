using UnityEngine;
using System.Collections;

public class FlipOnCapsule : MonoBehaviour
{
    [Header("Settings")]
    public Transform mapRoot;   // assign MapRoot here
    public float rotationDuration = 0.4f;
    public bool smooth = true;

    private bool isRotating = false;
    private bool is90 = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if we hit the player (with the BallController)
        if (other.CompareTag("Circle") || other.CompareTag("Capsule"))
        {
            Debug.Log("FlipOnCapsule: Triggered by Player/Capsule!");
            TryFlip();
        }
    }

    void TryFlip()
    {
        if (isRotating || mapRoot == null)
        {
            Debug.LogWarning($"FlipOnCapsule: Can't flip. isRotating={isRotating}, mapRoot={mapRoot}");
            return;
        }
        StartCoroutine(RotateMap());
    }

    IEnumerator RotateMap()
    {
        isRotating = true;

        float startAngle = mapRoot.eulerAngles.z;
        float endAngle = is90 ? 0f : 90f;

        Debug.Log($"Starting rotation: {startAngle}° to {endAngle}°");

        Quaternion startRot = Quaternion.Euler(0, 0, startAngle);
        Quaternion endRot = Quaternion.Euler(0, 0, endAngle);

        if (!smooth)
        {
            mapRoot.rotation = endRot;
        }
        else
        {
            float t = 0;
            while (t < rotationDuration)
            {
                t += Time.deltaTime;
                float progress = t / rotationDuration;
                mapRoot.rotation = Quaternion.Slerp(startRot, endRot, progress);
                yield return null;
            }
        }

        mapRoot.rotation = endRot;

        is90 = !is90;
        isRotating = false;
        Debug.Log($"Rotation complete. Now at {endAngle}°, next will be {(is90 ? 90f : 0f)}°");
    }
}