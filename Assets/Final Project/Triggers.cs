using UnityEngine;

public class Triggers : MonoBehaviour
{
    public GameObject camera1;
    public GameObject camera2;
    public GameObject player;
    public GameObject newPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            if (gameObject.name.Contains("Portal"))
            {
                camera2.SetActive(false);
                player.SetActive(false);
                newPlayer.SetActive(true);
            }
            else
            {
                camera1.SetActive(false);
            }
        }
    }
}
