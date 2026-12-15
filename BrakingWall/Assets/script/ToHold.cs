//物を掴む
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class ToHold : MonoBehaviour //わかりやすいい変数名に変えておきました( ^-^井)
{
    [SerializeField] SliderExample sliderExample;//SliderExampleクラス
    [SerializeField] UIChange uIChange; //UIChangeクラス
    [SerializeField] PlayerRotation playerRotation;//PlayerRotationクラス
    private boomEnemyAI boomerAI;//boomEnemyAIクラス
    private BombThrow bombT;//BombThrowクラス
    private CircleCollider2D bombCollider;//爆弾のBoxCollider2D
    [SerializeField] private Transform grabPoint;//掴む位置
    [SerializeField] private Transform rayPoint;//Rayの発射位置  調べている場所が一緒なのでgrabPointに役割を集めました
    private float rayDistance = 0.5f;//Rayの距離
    private bool hold = false;//掴んでいるか判定
    private bool thereissutamina = false;//スタミナが足りているか判定
    private GameObject bomb;//掴んでいる爆弾
    RaycastHit2D hit;//Rayの当たり判定
    private void Start()
    {

    }

    void Update()
    {
        //Debug.Log($"入ってる？{bomb}");
        //掴んでいい時
        if (hold == true)
        {
            //爆弾が存在しているとき
            if (bomb != null)
            {
                //運ぶ
                Hold();
            }
            else
            {
                //掴んでいない状態にする
                hold = false;
                uIChange.ChangeImage2();
            }

        }
       
    }
    //Rayを飛ばして爆弾を掴む
    public void Ray(InputAction.CallbackContext context)
    {
        //入力の状態が始まった時
        if (context.started)
        {
            //Rayを飛ばす
            hit = Physics2D.Raycast(grabPoint.position, transform.right, rayDistance);
            Debug.DrawRay(grabPoint.position, transform.forward.normalized * 10, Color.red);
            //Rayが当たって当たったオブジェクトのタグが爆弾だった時
            if (hit.collider != null && hit.collider.tag == "Color_Blue" || hit.collider != null && hit.collider.tag == "Color_Green" || hit.collider != null && hit.collider.tag == "Color_Red")
            {

                //掴んでいない時
                if (hold == false)
                {
                    thereissutamina = sliderExample.IsStaminaAvailable();
                    if (thereissutamina == true)
                    {
                        Debug.Log("スタミナが足りるよん");
                        //掴む爆弾を取得
                        bomb = hit.collider.gameObject;
                        bombCollider = bomb.GetComponent<CircleCollider2D>();
                        //掴む爆弾のBoxCollider2Dを無効化
                        bombCollider.enabled = false;
                        //掴む爆弾のboomEnemyAIクラスを取得
                        boomerAI = bomb.GetComponent<boomEnemyAI>();
                        //掴んでいる状態にする
                        hold = true;
                        uIChange.ChangeImage1();
                        playerRotation.Holdbombhandover(hold);//掴んでいるかPlayerRotationクラスに教える（掴んでる）
                        boomerAI.Holdbombhandover(hold);//掴んでいるかboomEnemyAIクラスに教える（掴んでる）
                        playerRotation.Holdbombnamehandover(bomb);//掴んでいる爆弾の名前をPlayerRotationクラスに渡す
                        boomerAI.Holdbombnamehandover(bomb);//掴んでいる爆弾の名前をboomEnemyAIクラスに渡す

                    }
                    else
                    {
                        Debug.Log("スタミナが足りないよん");
                        //スタミナが足りない時の処理（必要に応じて追加）
                    }
                }
            }
            else
            {
                //掴んでいる時
                if (hold == true)
                {
                    //掴む爆弾のBoxCollider2Dを有効にする
                    bombCollider.enabled = true;
                    //掴む爆弾のBombThrowクラスを取得
                    bombT = bomb.GetComponent<BombThrow>();
                    Debug.Log("掴んでいる爆弾を投げるよん");
                    //掴んでいる爆弾を投げる
                    bombT.Throw();
                    //掴んでいる状態を解除
                    hold = false;
                    playerRotation.Holdbombhandover(hold);//掴んでいるかPlayerRotationクラスに教える（掴んでない）
                    boomerAI.Holdbombhandover(hold);//掴んでいるかboomEnemyAIクラスに教える（掴んでない）
                    uIChange.ChangeImage2();
                }
            }    
        }
    }
    //爆弾が自爆したとき
    public void SelfDestruct()
    {
        //if (boomEnemyAI == null)
        //{
        //    GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
        //    foreach (GameObject playerObject in enemies)      //集めたプレイヤーを探索する
        //    {
        //        Debug.Log(playerObject);
        //        boomEnemyAI = playerObject.gameObject.GetComponent<boomEnemyAI>();
        //    }
        //}
        if (bomb == null) SearchBomb();
        Debug.Log(bomb);                                                //スポーンした奴がbombとEnemyAIが入っていない=>入らないと敵が死なない＆飛んでいかない
        Debug.Log($"AI{boomerAI}");
        if(boomerAI == null) boomerAI = bomb.gameObject.GetComponent<boomEnemyAI>();      //スポーンした奴がnukkエラーを吐く位置
        //掴んでいる状態を解除
        hold = false;
        playerRotation.Holdbombhandover(hold);//掴んでいるかPlayerRotationクラスに教える（掴んでない）
        boomerAI.Holdbombhandover(hold);//掴んでいるかboomEnemyAIクラスに教える（掴んでない）
        uIChange.ChangeImage2();
    }

    //運ぶ
    void Hold()
    {
        //掴んでいる爆弾の位置を掴む位置に合わせる
        bomb.transform.position = grabPoint.position;
    }
    /// <summary>
    /// つかんでいる爆弾を探す
    /// </summary>
    private void SearchBomb() 
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); //プレイヤーtag持ちを集める
        foreach (GameObject enemyObject in enemies)      //集めたプレイヤーを探索する
        {
            //特定タグ持ちを探索
            if (enemyObject.CompareTag("Color_Red") || enemyObject.CompareTag("Color_Green") || enemyObject.CompareTag("Color_Blue"))
            {
                float dist = Vector3.Distance(grabPoint.transform.position, enemyObject.transform.position);//プレイヤーとの距離を確認
                if (dist < 10)   //一定距離以内なら取得する
                {
                    bomb = enemyObject;
                }
                boomerAI = enemyObject.gameObject.GetComponent<boomEnemyAI>();
            }
            
        }
        if (boomerAI == null&& bomb != null) boomerAI = bomb.gameObject.GetComponent<boomEnemyAI>();
    }
}