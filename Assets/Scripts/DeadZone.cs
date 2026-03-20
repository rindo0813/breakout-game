using UnityEngine;

public class DeadZone : MonoBehaviour
{
    public GameManager gameManager;
    //OnTriggerEnter2D→触れたものの名前を呼ぶメソッド
    //引数は触れたものの情報が入った変数
    //Collider2D→型 collision→変数
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //collision→触れた相手の情報
        //CompareTag→その物体のタグを調べるもの
        //触れた情報のタグがballならば
        if(collision.CompareTag("Ball"))
        {
            //gameManagerのLoseLifeメソッドを呼び出し
            gameManager.LoseLife();

            //ボールを中央に戻す
            //.transform→オブジェクトの【位置、回転、大きさ】
            //.position→現在の位置
            collision.transform.position = Vector3.zero;

            //速度を止める
            //Rigibody2D→型, rb→変数
            //GetComponent→物の中の部品を取ってくる関数
            //collision→触れてきたボールのこと、だからそのボールの物理を取得する
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            //壁などにはない為はじくことができる
            if (rb != null)
            {
                //取ったrigibody2dからvelocity(速度)
                //vector2は(x,y)を表してる。(3,5)なら右上に進んでく
                rb.linearVelocity = Vector2.zero;

                //ゲームオーバーでなければボールを再発射する
                if(gameManager.life > 0)
                {
                    //StartCoroutine→待てるモード起動
                    //LaunchBallAfterDelay→下で作ったメソッド名　呼び出してる
                    //rb→ボールの情報を渡してる
                    StartCoroutine(Delay(rb));
                }
            }
        }
    }

    //待ってからボールを発射するメソッド
    //System.Collections.IEnumerator 関数名(引数)　　途中で待つことができる関数
    private System.Collections.IEnumerator Delay(Rigidbody2D rb)
    {
        //yield return～　return以下になるまで待つ！
        yield return new WaitForSeconds(1f); //1秒待つ

        //ランダムな方向でボールを飛ばす
        //Random.Range(最小f, 最大f) 最小～最大の範囲でランダムな数値を
        //float→小数の型
        float randomX = Random.Range(-1f, 1f);
        //linearVelocity→新しいunityでの速度の表し方
        //Vector2(randomX * 3f, 5f)　この速度データをnewで新しく作ってる
        rb.linearVelocity = new Vector2(randomX * 3f, 5f);
    }
}
