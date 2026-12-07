using System;
using MyAssets;

namespace Game2
{
    using UnityEngine;
    public class GameManager : MonoBehaviour
    {
        public static int Score{get; set;}
        private void Start()
        {
            GameManager.Score++;
            Debug.Log($"足し算の実行{MyMath.Add(5, 5)}");
        }

        private void Update()
        {
            Player2 player = FindAnyObjectByType<Player2>();
            Debug.Log($"プレイヤーとカメラの距離{MyAssets.MyMath.Distance(player.transform , Camera.main.transform)}");
        }
    }
}
