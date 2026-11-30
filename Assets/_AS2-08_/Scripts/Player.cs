using _AS2_08_.Scripts;
using UnityEngine;

public struct Player : Character
{
    public string Name { get; set; }
    public Vector3 Position{ get; set; }
    public Vector3 Angles{ get; set; }
    public Vector3 Scale{ get; set; }
    private GameObject Shape{ get; set; }

    private Rigidbody rb;

    public Player(string name)
    {
        Name = name;
        Position = Vector3.zero;
        Angles = Vector3.zero;
        Scale = Vector3.one;
        Shape = null;
        rb = null;
    }

    public void CreateShape()
    {
        // 形状を生成する
        Shape = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Shape.transform.position = Position;
        Shape.transform.rotation = Quaternion.Euler(Angles);
        Shape.transform.localScale = Scale;
        Shape.name = Name;
        
        rb = Shape.AddComponent<Rigidbody>();
    }

    public void Update()
    {
        Shape.transform.position = Position + rb.linearVelocity;
        Shape.transform.rotation = Quaternion.Euler(Angles);
        Shape.transform.localScale = Scale;
    }
    
}
