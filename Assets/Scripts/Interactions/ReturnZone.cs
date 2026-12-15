using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ReturnZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    /// <summary>
    /// 영역(여기선 바닥)에 닿았을 때 아이템을 제자리에 돌려놓는 역할
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        ReturnItem item = other.GetComponentInParent<ReturnItem>();
 
        if (item != null)
        {
            item.InPlace();
        }
    }
}
