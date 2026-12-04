using UnityEngine;

public class VFXParticle : MonoBehaviour
{
    private SpriteRenderer sr;
    private Vector2 velocity;
    private Color startColor;

    private float lifetime;
    private float age;
    private float gravity;
    private float startSize;
    private float endSize;

    private VFXPool pool;//modified

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
        Vector2 position,
        Vector2 initialVelocity,
        Color color,
        float life,
        float gravityValue,
        float initialSize,
        float finalSize)
    {
        transform.position = position;

        velocity = initialVelocity;
        startColor = color;
        lifetime = life;
        gravity = gravityValue;
        startSize = initialSize;
        endSize = finalSize;

        age = 0f;

        sr.color = startColor;
        transform.localScale =
            Vector3.one * startSize;
    }

    private void Update()
    {
        age += Time.deltaTime;

        if (age >= lifetime)
        {
            pool.ReturnParticle(this);//modified
            return;
        }

        float t = age / lifetime;

        // Movement
        velocity.y -= gravity * Time.deltaTime;

        transform.position +=
            (Vector3)(velocity * Time.deltaTime);

        // Size
        float size = Mathf.Lerp(startSize, endSize, t);

        transform.localScale = Vector3.one * size;

        // Fade out
        Color color = startColor;
        color.a *= 1f - t;

        sr.color = color;
    }
    //The parts above is from ChatGPT.

    public void SetPool(VFXPool vfxPool)
    {
        pool = vfxPool;
    }
}
