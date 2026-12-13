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

//보통 3D 게임은 z축을 기준
//z축이 +면 앞 -면 뒤쪽으로 인식
//근데 현재 우리 랩터는 -쪽을 보고 있음 즉 뒤를 보고 있음
//이러면 랩터 모델을 회전시키기 보다 빈 게임 오브젝트로 부모를 만들어 자식을 배치하고 자식이 된 랩터를 회전싴 배치
//그래야 부모 오브젝트를 이동시키거나 회전시키거나 할때 z축 +를 z축 -를 뒤로 인식하기 편함