using UnityEngine;

public class DinoPositionController : MonoBehaviour
{
    public float dinoGapX;

    void Start()
    {

    }

    void Update()
    {
        float startPosX = (transform.childCount * -(dinoGapX / 2)) + (dinoGapX / 2);  // x축의 시작 포지션

        // 이 스크립트가 있는 오브젝트의 자식 오브젝트의 개수만큼 반복
        for (int i = 0; i < transform.childCount; i++)
        {
            // GetChild함수를 이용해 인덱스 번호(유니티에서 자식 오브젝트의 맨 위에서부터의 순서)순서대로 계산한 z값
            transform.GetChild(i).localPosition = new Vector3(startPosX + (dinoGapX * i), 0, 0);
        }
    }
}
