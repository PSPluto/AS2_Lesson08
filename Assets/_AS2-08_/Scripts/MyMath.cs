using UnityEngine;

namespace MyAssets
{
    public static class MyMath
    {
        /// <summary>
        /// 足し算
        /// </summary>
        /// <param name="a">num1</param>
        /// <param name="b">num2</param>
        /// <returns>a + b</returns>
        public static float Add(float a, float b)
        {
            return a + b;
        }

        public static float Distance(Transform a, Transform b)
        {
            return Vector3.Distance(a.position, b.position);
        }
    }
}