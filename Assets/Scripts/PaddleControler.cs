using UnityEngine;

public class PaddleControler : MonoBehaviour
{
    //1個の参照
    public float speed = 10f;
    //2個の参照
    private Rigidbody2D rb;
    //0個の参照
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //水平方向の入力を取得
        float inputX = Input.GetAxis("Horizontal");

        //パドルを左右に動かす
        rb.linearVelocity = new Vector2(inputX * speed, 0);
    }
}
