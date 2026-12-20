using UnityEngine;
using TMPro;

public class DinoCounter : MonoBehaviour
{
    public TextMeshPro dinoCountText;// 예가 띄울거 텍스트 역할
    public Transform dinoParent;// 텍스트로 띄운다 치자 누구의 자식을 띄울건데?? 가 예

    void Update()
    {
        dinoCountText.text = dinoParent.childCount.ToString();
    }
}