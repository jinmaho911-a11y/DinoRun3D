using UnityEngine;

public class DinoPositionController : MonoBehaviour
{
    public Transform raptors; // Raptor들을 관리할 부모 오브젝트
    public float radius = 5f; // 원의 반지름
    public float ratio = 0.1f; // 현재 각도

    void Start()
    {

    }

    void Update()
    {
        SetDinoPosition();

    }
    private void SetDinoPosition()
    {
        //360도 각도 계산을 위한 각도 증가값
        float angleStep = 360f / (raptors.childCount * ratio);

        for (int i = 0; i < raptors.childCount; i++)
        {
            //각 오브젝트의 배치 각도 계산
            float angle = i * angleStep;

            //각도를 라디안으로 변환
            float angleRad = angle * Mathf.Deg2Rad;

            //x와 z 좌표를 원형으로 계산
            float x = Mathf.Cos(angleRad) * radius;
            float z = Mathf.Sin(angleRad) * radius;

            // 새로운 위치로 자식 오브젝트를 위치시킴
            raptors.GetChild(i).localPosition = new Vector3(x, 0, z);


            if (raptors.childCount >= 10)
            {
                Destroy(raptors.GetChild(0).gameObject);
            }

        }
        
    }
}

//원형 배열 알고리즘 작동 원리
//360도 회전: 오브젝트를 원형으로 배치하기 위해 360도를 드랜스폼.차일드 카운터 * ratio 로 나눈 각도를 사용하여 각 오브젝트의 위치를 계산시킴

//Cosine/Sine 함수: 각 오브젝트의 좌표는 원을 따라 배치되며, Mathf.Cos()와 Mathf.Sin()함수를 사용해 X와 Z 좌표를 구합니다.

//Ratio 변수: 이 변수를 통해 오브젝트 간의 간격을 조절할수 있습니다.
//ratio가 클수록 오브젝트가 간격을 두고 배치되며, 작을수록 촘촘하게 배치됩니다.