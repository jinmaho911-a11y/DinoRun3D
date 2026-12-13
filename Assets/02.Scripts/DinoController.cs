using UnityEngine;

public class DinoController : MonoBehaviour
{
    public float XmoveSpeed;
    public float ZmoveSpeed;
    void Start()
    {
    }

    void Update()
    {
            transform.position += Vector3.forward * ZmoveSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += Vector3.left * XmoveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += Vector3.right * XmoveSpeed * Time.deltaTime;
        }
    }
}

//슈퍼 컴퓨터의 400번 업데이트 = X 3 X 400 = 1200
//일반 30번 업데이트 X 3 X 30 = 90
//숫펄  1x1/400x400x3= 3
//일봔 1x1/30x30x3= 3