using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private Light2D torchLight;

    [SerializeField] private float baseIntensity = 1f;
    [SerializeField] private float flickerStrength = 0.2f;
    [SerializeField] private float flickerSpeed = 8f;

    void Update()
    {
        float noise = Mathf.PerlinNoise(
            Time.time * flickerSpeed, 0f
        );

        torchLight.intensity = baseIntensity +
            (noise - 0.5f) * flickerStrength;
    }
}

