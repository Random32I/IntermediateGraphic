using UnityEngine;
using UnityEngine.InputSystem;

public class PortalBallFire : MonoBehaviour
{
    [SerializeField] GameObject portalBall;
    [SerializeField] GameObject portal;
    bool fireParticle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            portalBall.SetActive(true);
            fireParticle = true;
            portalBall.transform.parent = null;
        }

        if (fireParticle)
        {
            portalBall.GetComponent<Rigidbody>().AddForce((portal.transform.position - portalBall.transform.position));
        }
    }
}
