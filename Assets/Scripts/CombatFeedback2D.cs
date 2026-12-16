using UnityEngine;
using System.Collections;

public class CombatFeedback2D : MonoBehaviour
{
    public float shakeDuration = 0.12f;
    public float shakeAmount = 0.12f;
    public IEnumerator Shake(Transform cameraTransform)
    {
        if (!cameraTransform) yield break;
        Vector3 original = cameraTransform.localPosition;
        float t = 0;
        while (t < shakeDuration)
        {
            cameraTransform.localPosition = original + (Vector3)Random.insideUnitCircle * shakeAmount;
            t += Time.deltaTime;
            yield return null;
        }
        cameraTransform.localPosition = original;
    }
}