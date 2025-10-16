using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VasicVariables : MonoBehaviour
{
    public int gold = 0; //정수형(int)
    public float hp = 100.0f; //실수형 (float, 소수점이 있는 숫자, 끝에 'f' 필수)
    public string playerName = "홍길동"; // 문자열 (문자의 집합)
    private bool isAlive = true; //논리형(bool, 참/거짓을 나타냄) true/false




    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log("게임 시작"); //유니티 디버그에 메세지를 출력




        if (gold > 50)
        {
            Debug.Log("아이템을 구매할 수 있습니다.");
        }
        else if (gold < 50)
        {
            Debug.Log("아이템을 구매할 골드가 부족합니다");

        }
        }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("게임 진행중입니다.");

        if (Input.GetKeyDown(KeyCode.Space)) //space 버튼을 눌렀을때 true 
        {
            gold = gold + 10; //gold에 gold + 10을 추가한 값을 넣는다.
            Debug.Log("현재 골드 : " + gold); //유니티 콘솔에 현재 gold값을 띄어준다.
        }
    }
}
