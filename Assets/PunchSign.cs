using UnityEngine;

public class PunchSign : MonoBehaviour
{
    public Animator dooranimator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (dooranimator == null)
        {
            dooranimator = GetComponent<Animator>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag ==  "PlayerBoxingHand")
        {

            dooranimator.SetBool("IsOpen", true);
        }
    }
}
