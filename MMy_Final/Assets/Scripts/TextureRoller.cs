using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureRoller : MonoBehaviour

{

public float speed = .5f;

Renderer rend;
float offset;


void Start()
{
    rend = GetComponent<Renderer>();
}
void Update()
{
    offset += Time.deltaTime * speed;

    if (offset > 1)
         offset -= 1;

    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(0, offset);
}
    
}
