using UnityEngine;

public class wallMove : MonoBehaviour
{
    [SerializeField] private float wallmovespeed = 0.5f; // 壁の移動速度
    [SerializeField] private float delayTime;   //動くまでの待ち時間
    private float wallpositionX; // 壁のX軸
    private float wallpositionY; // 壁のY軸
    private float delayCountTime = 0;
    void Start()
    {
        if (delayTime <= 0) delayTime = 5;  //入力忘れ、ミスなら５秒待つ
        wallpositionX = this.transform.position.x;
        wallpositionY = this.transform.position.y;
    }
    void Update()
    {
        if(delayTime < (delayCountTime  += Time.deltaTime))     //ディレイをつける
        {
            wallpositionX = wallpositionX + wallmovespeed * Time.fixedDeltaTime;    //壁が迫ってくるようにする
            gameObject.transform.position = new Vector3(wallpositionX, wallpositionY); // カメラの位置をプレイヤーの位置に合わせる　<=　自分に自分の場所を入れてるけど大丈夫？

        }
    }
    public float handover()
    {
        //動いているかを返す
        return wallpositionX;
    }
}
