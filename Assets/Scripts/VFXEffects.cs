using UnityEngine;

public class VFXEffects : MonoBehaviour
{
    [SerializeField] private VFXPool pool;

    [Header("Landing VFX")]
    public int dustCount = 30;
    public int debrisCount = 20;

    [Header("Stomp VFX")]
    public int sparkCount = 60;
    public int stompDebrisCount = 40;

    public void PlayLanding(Vector2 position)
    {
        // Dust
        for (int i = 0; i < dustCount; i++)
        {
            SpawnParticle(
                position,
                new Vector2(
                    Random.Range(-3f, 3f),
                    Random.Range(0.2f, 1.5f)),
                new Color(0.8f, 0.8f, 0.8f, 0.65f),
                Random.Range(0.4f, 0.8f),
                -0.2f,
                0.12f,
                0.45f
            );
        }

        // Debris
        for (int i = 0; i < debrisCount; i++)
        {
            SpawnParticle(
                position,
                new Vector2(
                    Random.Range(-4f, 4f),
                    Random.Range(2f, 5f)),
                new Color(0.45f, 0.35f, 0.2f),
                Random.Range(0.3f, 0.7f),
                12f,
                0.12f,
                0.02f
            );
        }
    }

    public void PlayStomp(Vector2 position)
    {
        // Flash
        SpawnParticle(
            position,
            Vector2.zero,
            new Color(1f, 0.95f, 0.6f, 1f),
            0.15f,
            0f,
            0.2f,
            1.4f
        );

        // Sparks
        for (int i = 0; i < sparkCount; i++)
        {
            Vector2 direction =
                Random.insideUnitCircle.normalized;

            SpawnParticle(
                position,
                direction * Random.Range(3f, 8f),
                new Color(1f, 0.7f, 0.1f, 1f),
                Random.Range(0.2f, 0.5f),
                2f,
                0.15f,
                0.01f
            );
        }

        // Debris
        for (int i = 0; i < stompDebrisCount; i++)
        {
            SpawnParticle(
                position,
                new Vector2(
                    Random.Range(-5f, 5f),
                    Random.Range(1f, 5f)),
                new Color(1f, 0.35f, 0.05f, 1f),
                Random.Range(0.4f, 0.8f),
                8f,
                0.18f,
                0.03f
            );
        }
    }

    private void SpawnParticle(
        Vector2 position,
        Vector2 velocity,
        Color color,
        float lifetime,
        float gravity,
        float startSize,
        float endSize)
    {
        VFXParticle particle = pool.GetParticle();

        particle.Initialize(
            position,
            velocity,
            color,
            lifetime,
            gravity,
            startSize,
            endSize
        );
    }
}//This scripts is from ChatGPT
