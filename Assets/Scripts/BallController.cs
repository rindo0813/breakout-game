using UnityEngine;

public class BallController : MonoBehaviour
{
    //1個の参照
    public float speed = 5f;
    //2個の参照
    private Rigidbody2D rb;
    //0個の参照
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //ボールの初期方向をランダムに設定
        Vector2 initialDirection = new Vector2(Random.Range(-1f, 1f), 1).normalized;
        rb.linearVelocity = initialDirection * speed;
    }

    //void Start()  ゲーム開始時に1回だけ実行される
    //void Update()  毎フレーム実行される
    //void FixedUpdate()  物理演算のたびに実行される

    void Update()
    {
        //速度が0に近い場合は無視
        if(rb.linearVelocity == Vector2.zero) return; //ifが否定ならreturn以下を実行しない

        Vector2 vel = rb.linearVelocity;
        bool changed = false;
        
        //ｙ方向の速度は下に向かって動くときはマイナスになる
        //だから、Math.Absで絶対値を取ってそれで比較する
        if(Mathf.Abs(rb.linearVelocity.y) < 0.5f)
        {
            //変数 = (条件) ? 条件がtrueのとき : 条件がfalseのとき;
            //ただ、y速度のみをいじったため速度のバランスが崩れてしまう。だから次の行
            vel.y = (vel.y >= 0) ? 0.5f : -0.5f;
            //normalizedで方向のみを取り出し、スピードを掛けることで正常な速度に戻してる
            changed = true;
        }

        //こっちはx軸の動きを修正
        if(Mathf.Abs(vel.x) < 0.5f)
        {
            vel.x = (vel.x >= 0) ? 0.5f : -0.5f;
            changed = true;
        }

        //該当した場合のみ速度を調整するよと
        if(changed)
        {
            rb.linearVelocity = vel.normalized * speed;
        }
    }
}
