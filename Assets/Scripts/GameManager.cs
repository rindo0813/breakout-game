using UnityEngine;
using TMPro; //テキストを使う
public class GameManager : MonoBehaviour
{
  //変数ゾーン
    public int life = 3; //int ライフ数(初期値)
    public TextMeshProUGUI LifeText; //ライフ表示用
    public GameObject gameOverText; //ゲームオーバー用

    //スコア用変数
    public int score = 0;
    public int combo = 0;
    public TextMeshProUGUI ScoreText; //TextMeshProGUI　画面に文字を表示するための型


  //start関数
    void Start() //ゲームが始まった瞬間に1回だけ実行される関数
    {
        UpdateLifeUI(); //最初にUI更新
        UpdateScoreUI();
    }

    //LoseLifeというメソッド名
    public void LoseLife()
    {
        life--;
        combo = 0; //落ちたらコンボリセット
        UpdateLifeUI(); //ライフ減ったらUI更新
        Debug.Log("残りライフ：" + life);

        if(life <= 0)
        {
            //デバッグ用(確認用なのでゲーム画面には反映されない)
            Debug.Log("ゲームオーバー");
            gameOverText.SetActive(true); //表示する
            //ゲームの時間を操作できる
            //1→通常　0.5→半分速度　2→2倍速　0→完全停止
            Time.timeScale = 0;
        }
    }

    //ブロックが壊れたときの処理
    //スコアやコンボはゲーム全体で管理する情報のためgamemanagerに書く
    public void AddScore()
    {
      combo++;
      score += 100 * combo; //通常スコア

      if(combo == 5)
      {
        score += 500;
        Debug.Log("５コンボボーナス! +500点");
      }else if(combo == 10)
      {
        score += 1000;
        Debug.Log("10コンボボーナス! +1000点");
      }else if(combo == 20)
      {
        score += 2000;
        Debug.Log("20コンボボーナス! +2000点");
      }

      UpdateScoreUI();
      Debug.Log("スコア" + score + "コンボ" + combo);
    }

  //UI更新用メソッド
    void UpdateLifeUI()
    {
        LifeText.text = "Life" + life;
    }

    void UpdateScoreUI()
    {
      ScoreText.text = "Score" + score;
    }
}
