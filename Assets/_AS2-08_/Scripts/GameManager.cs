using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Player PlayerInstance1;
    public Player PlayerInstance2;
    public Game2.GameManager Game2Manager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerInstance1 = new Player("ぷれいやーA");
        PlayerInstance1.CreateShape();
        
        PlayerInstance2 = new Player("ぷれいやーB");
        PlayerInstance2.CreateShape();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerInstance1.Update();
        PlayerInstance2.Update();
        
        PlayerInstance1.Position += new Vector3(5 * Time.deltaTime, 0, 0 );
        PlayerInstance2.Position += new Vector3(-5 * Time.deltaTime, 0, 0);
    }
}
