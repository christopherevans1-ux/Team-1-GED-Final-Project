using UnityEngine;
using System.Collections.Generic;

public class VFXPool : MonoBehaviour
{
    [SerializeField] private VFXParticle particlePrefab;

    public bool usePooling = false;

    private Stack<VFXParticle> particles = new Stack<VFXParticle>();

    public VFXParticle GetParticle()
    {
        VFXParticle particle;

        if(usePooling && particles.Count > 0)
            particle = particles.Pop();
        else
            particle = Instantiate(particlePrefab,transform);

        particle.SetPool(this);
        particle.gameObject.SetActive(true);
        return particle;
    }

    public void ReturnParticle(VFXParticle particle)
    {
        if(usePooling)
        {
            particle.gameObject.SetActive(false);
            particles.Push(particle);
        }
        else
            Destroy(particle.gameObject);
    }
}
