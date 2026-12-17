using UnityEngine;

public class inputRotatCheck : MonoBehaviour
{
    PlayerMove pMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //
        pMove = this.transform.GetComponent<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
