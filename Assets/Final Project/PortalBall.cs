using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PortalBall : MonoBehaviour
{
    [SerializeField] GameObject portal;
    [SerializeField] GameObject portalParticles;
    [SerializeField] GameObject portalLight;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Wall")
        {
            portal.SetActive(true);
            portalParticles.SetActive(true);
            portalLight.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
