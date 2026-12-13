
using Unity.VisualScripting;
using UnityEngine;

public class DinoPositionController : MonoBehaviour
{
    public float daching;

    void Start()
    { 
    }

    void Update()
    {
        //이 스크립트가 있는 오브젝트의 자식 오브젝트의 개수만큼 반복
        //for (int i = 0; i < transform.childCount; i++)
        //{
        //    //x축의 간격
        //    float x = i * 3;

        //    // 갯 차일드 함수를 이용해 인덱스 번호(유니티에서 자식 오브젝트의 위에서부터 순서) 순서대로 겟고 위에서 계산한 z값으로 배치
        //    transform.GetChild(i).localPosition = Vector3.right * x;



        //}
        //이 스크립트가 있는 오브젝트의 자식 오브젝트의 개수만큼 반복
        for (int i = 0; i < transform.childCount/2; i++)
        {
            //x축의 간격
            float x = i * daching;
            

            // 갯 차일드 함수를 이용해 인덱스 번호(유니티에서 자식 오브젝트의 위에서부터 순서) 순서대로 겟고 위에서 계산한 z값으로 배치
            transform.GetChild(i).localPosition = Vector3.right * x;
            for (int j = 0; j < transform.childCount / 2; j++)
            {
                transform.GetChild(i).localPosition = Vector3.right * -x;
            }
        }
        

    }
}
