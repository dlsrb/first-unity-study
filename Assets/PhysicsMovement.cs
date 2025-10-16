using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsMovement : MonoBehaviour
{
    public float moveSpeed = 20f; //이동 속도
    public float jumpForce = 5f;  //점프 힘

    public Rigidbody rigidbody; //Rigidbody 컴포넌트를 받아올 변수

    private bool isGrounded; //바닥에 닿아 있는지 확인할 bool 변수
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()

   {
        //이동 처리
        float moveX = Input.GetAxis("Horizontal"); //좌우 이동
        float moveZ = Input.GetAxis("Vertical"); // 앞뒤 이동

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized; //이동 방향 벡터

        // Rigidbody에 힘을 주어 이동
        rigidbody.MovePosition(transform.position + moveDirection * moveSpeed * Time.deltaTime);

        //점프 처리
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        }
    void OnCollisionStay(Collision collision)
    {
        isGrounded = true; // 바닥에 닿았을 때
    }
    void OnCollisionExit(Collision collision)
    {
        isGrounded = false; //바닥에 떨어졋을때
    }
}

