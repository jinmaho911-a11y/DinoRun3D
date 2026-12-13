using UnityEngine;

public class DinoCamera : MonoBehaviour
{
    public Transform target;//따라갈 오브젝트
    public Vector3 offset;//카메라 고정된 위치

    void Start()
    {
        offset = target.position - transform.position; //타겟과 카메라 사이 거리
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            //카메라 새 위치 계산
                Vector3 newPosition = new(transform.position.x, transform.position.y, target.position.z - offset.z);
            //카메라 위치 업뎃    
            transform.position = newPosition;
        }
    }
}

// target: 카메라가 따라갈 오브젝트의 프랜스폼을 할당 예는 z축으로만 감
//RectOffset: 카메라가 오브젝트 따라가되 특정 거리 유지 위한 값 타겟에서 현재 카메라 자신의 위치를 빼서 얼마 만큼 거리를 유지하고 있는지 스타트 함수에서 계산
//LastUpdate: 카메라 업데이트는 lasteUpdate에서 실행하여 프레임마다 오브젝트의 최종 위치가 계산된후 카메라가 그곳으로 이동
//newPosition: z 축 방향으로 타겟 오브젝트를 오프셋 값 만큼 뒤에서 따라가되 X와 Y좌표는 고정된 오프셋 값을 유지합니다
//이 스크립트를 카메라에 부착하고 target으로 플레이어나 움직이는 오브젝트 설정하면 됨