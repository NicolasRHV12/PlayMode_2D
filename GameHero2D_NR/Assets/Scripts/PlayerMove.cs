using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D _Rigidbody2D;
    float horizontal;
    public float speed=5f;

    // Start is called before the first frame update
    void Start()
    {
        _Rigidbody2D=GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    public void FixedUpdate()
    {
       
        _Rigidbody2D.velocity=new Vector2(horizontal* speed, _Rigidbody2D.velocity.y);
    }
}
