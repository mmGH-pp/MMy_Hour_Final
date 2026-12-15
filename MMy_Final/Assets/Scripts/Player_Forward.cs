using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Forward : MonoBehaviour
{

    public float forwardSpeed = 1f;
    public float backwardSpeed = 0.5f;
    public float strafeSpeed = 3f;
    public float bounds = 2f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         // Forward and backward movement
        float zMove;

        if (Input.GetKey(KeyCode.W))
        {
            zMove = forwardSpeed * Time.deltaTime;
        }
        else
        {
            zMove = -backwardSpeed * Time.deltaTime;
        }

        
        float xMove = Input.GetAxis("Horizontal")
                      * strafeSpeed * Time.deltaTime;

       
        Vector3 position = transform.position;

        position.x += xMove;
        position.z += zMove;

        
        position.x = Mathf.Clamp(position.x, -bounds, bounds);

        transform.position = position;
    }
}
