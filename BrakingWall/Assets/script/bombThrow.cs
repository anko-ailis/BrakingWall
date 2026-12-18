//爆弾を投げる
using UnityEngine;
using UnityEngine.InputSystem;
public class BombThrow : MonoBehaviour
{
    [SerializeField] GameObject playerGameObject;   //プレイヤー
    [SerializeField] Transform throwPosition;      //投げる向き
    [SerializeField] PlayerRotation playerR;//PlayerRotationクラス
    private PlayerMove pMove;
    private Vector2 GrabRotatPos;
    private Vector2 throwRotat;
    private bool moving = false;//爆弾が動いているか判定
    private float speed = 5f; // 移動速度
    private float moveX = 0;//移動方向X
    private float moveY = -10;//移動方向Y
    //private int direction = 0;//プレイヤーの向き
    boomEnemyAI BomAI;

    private void Start()
    {
        
        if (playerGameObject == null)   //プレイヤーを探して入れる
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject playerObject in enemies)      //集めたプレイヤーを探索する
            {
                if(playerObject != null)
                playerGameObject = playerObject.gameObject;
                pMove = playerGameObject.transform.parent.GetComponent<PlayerMove>();
                //Debug.Log($"{playerGameObject}");
            }
        }/*
        if(throwPosition ==null)    //投げる位置をローカルで取得
        {
            throwPosition = playerGameObject.transform.GetChild(1);
            Debug.Log($"MyChild::{throwPosition},{throwPosition.localPosition}");
        }*/
    }
    void Update()
    {
        //Debug.Log($"moving/{moving}");
        BomAI = this.gameObject.GetComponent<boomEnemyAI>();
       
        if (pMove.inputX != 0 || pMove.inputY != 0)
        {
            //プレイヤーと投げる位置の差から飛んでいく向きを測定
            //moveX = throwRotat.x * 10;
            //moveY = throwRotat.y * 10;
            moveX = pMove.inputX * 10;
            moveY = pMove.inputY * 10;
            //Debug.Log($"X{pMove.inputX}/:/{moveX}");
            //Debug.Log($"{pMove.inputY}/:/{moveY}");
        }
        //爆弾が動いていい時
        if (moving == true)
        {
            //Debug.Log($"{moveX}={pMove.inputX * 10} / {moveY}={pMove.inputY * 10}");
            //爆弾を動かす
            this.transform.position += new Vector3(moveX, moveY, 0) * speed * Time.deltaTime;
            
        }
    }
    //投げる
    public void Throw()
    {
        //爆弾が動くことを許可する
        moving = true;

        

        /*
        //プレイヤーの向きをplayerRに聞く
        direction = playerR.directionhandover();
        //プレイヤーの向きに合わせて爆弾の移動方向を決める
        switch (direction)
        {
            case 1: // 上
                moveX = 0;
                moveY = 10;
                break;
            case 2: // 左
                moveX = -10;
                moveY = 0;
                break;
            case 3: // 下
                moveX = 0;
                moveY = -10;
                break;
            case 4: // 右
                moveX = 10;
                moveY = 0;
                break;
        }*/
    }
    //動いているかを教える
    public bool handover()
    {
        //爆弾が動いているかを返す
        return moving;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //爆弾が壁に当たったら
        if (moving )
        {
            if ( !collision.gameObject.transform.CompareTag("Player"))
            {   //爆弾を止める
                BomAI.SelfDestruct();
            }    
        }
    }

    //移動入力を受け取るメソッド  つかみ位置を変更する
    public void OnMove(InputAction.CallbackContext context)
    {
        //移動入力を取得
        GrabRotatPos = context.ReadValue<Vector2>();
        //Debug.Log($"Grab");
        if (GrabRotatPos.x != 0 || GrabRotatPos.y != 0)
        throwRotat = GrabRotatPos;
        //Debug.Log($"Throw{throwRotat}");
    }
}
