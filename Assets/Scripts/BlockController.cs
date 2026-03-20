using UnityEngine;

public class BlockController : MonoBehaviour
{
    //GameManager型のgameManager変数
    //この場合はGameManagerスクリプトの関数を使うことができる　そのためにpublicにしてた
    private GameManager gameManager;

    void Start()
    {
        //同じオブジェクトの部品が欲しい　→　GetComponent
        //別のオブジェクトのスクリプトが欲しい　→　FindObjectOfType
        //今回はGameManagerと連結する必要があった
        gameManager = FindObjectOfType<GameManager>();
    }
    //0個の参照
    void OnCollisionEnter2D(Collision2D collision)
    {
        //衝突したオブジェクトがボールか確認
        if (collision.gameObject.CompareTag("Ball"))
        {
            gameManager.AddScore();
            //ブロックを削除
            Destroy(gameObject);
        }
    }
}
