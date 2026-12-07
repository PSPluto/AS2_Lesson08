using UnityEngine;
using UnityEngine.EventSystems;

namespace Game2
{
    public class Player2 :MonoBehaviour,IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            GameManager.Score++;
            Debug.Log($"スコア:{GameManager.Score}");
        }
    }
}