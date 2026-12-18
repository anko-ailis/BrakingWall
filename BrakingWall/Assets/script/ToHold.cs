//物を掴む
using NUnit;
using System;
using System.Drawing;
using Unity.Mathematics;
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
    [SerializeField] private boomEnemyAI boomerAI;//boomEnemyAIクラス
    private BombThrow bombT;//BombThrowクラス
    private CircleCollider2D bombCollider;//爆弾のBoxCollider2D
    [SerializeField] private Transform grabPoint;//掴む位置
    //[SerializeField] private Transform rayPoint;//Rayの発射位置  調べている場所が一緒なのでgrabPointに役割を集めました
    private float rayDistance = 0.5f;//Rayの距離
    private bool hold = false;//掴んでいるか判定
    private bool thereissutamina = false;//スタミナが足りているか判定
    private GameObject bomb;//掴んでいる爆弾
    private InputAction Input;
    [SerializeField]PlayerMove pMove;
    RaycastHit2D hit;//Rayの当たり判定
    private Vector2 rayBox;
    private Ray2D ray;

    private void Start()
    {
        pMove = this.transform.GetComponent<PlayerMove>();
        rayBox = new Vector2(1f, 0.5f);
        Input = new InputAction(type: InputActionType.Button);
        Input.AddBinding("<Keyboard>/f");
        Input.Enable();
    }

    void Update()
    {
        //外部参照がnullになった際に再度入れるもの
        if (playerRotation == null)
            playerRotation = this.transform.GetChild(0).gameObject.GetComponent<PlayerRotation>();
        if (grabPoint == null)
            grabPoint = this.transform.GetChild(0).transform.GetChild(0);
        if (pMove == null)
            pMove = this.transform.GetComponent<PlayerMove>();
        if (Input.WasPressedThisFrame())
        {
            Debug.Log("F pressed this frame!");
            Ray();
        }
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
        Debug.DrawRay(grabPoint.position, this.transform.GetChild(0).transform.forward.normalized * rayDistance, UnityEngine.Color.red);
        Vector3 forward = transform.TransformDirection(Vector3.forward) * 10f;
        Debug.DrawRay(transform.position, forward, UnityEngine.Color.green);
        if (hold)
            rayDistance = math.INFINITY;
        else
            rayDistance = 0.5f;
        //Debug.Log($"hold::{hold}/bomb::{bomb}");
    }
    //Rayを飛ばして爆弾を掴む
    public void Ray()//InputAction.CallbackContext context
    {

        //入力の状態が始まった時
        //if (context.started)
        //if (Input.IsPressed())
        //{
        //Debug.Log($"player{this.transform.GetChild(0).transform.position}");
        //Debug.Log($"grab{grabPoint.position}");
        if (pMove == null)
        {
            pMove = this.transform.GetComponent<PlayerMove>();
        }
        else
        {
            //Debug.Log($"pMoveVecter{pMove.inputX}:{pMove.inputY}");
        }
        //Debug.Log($"{grabPoint}/{pMove.transform.name}/{rayDistance}");
        //Debug.Log($"{pMove.gameObject.name}");
        //Rayを飛ばす   ＝＞[向きが常に右を向くためそれをどうにかする]InputSystemの入力からむきを決める
        hit = Physics2D.Raycast(grabPoint.position,new Vector2(pMove.inputX ,pMove.inputY) , rayDistance);//playerがリスポーン時pMoveがnullになるためどうにかする

        //Vector2 rayPoint = new Vector2(grabPoint.position.x,grabPoint.position.y);
        // 重なっている Collider2D を取得
        //Collider2D[] hits = Physics2D.OverlapBoxAll(rayPoint, rayBox, 0);
        //Debug.Log($"hits{hit.transform.gameObject}");

        //Debug.Log(this.transform.GetChild(0));
        //Rayはあくまで当たったもののみで最初からあるものは反応しない
        //hit = Physics2D.BoxCast(grabPoint.position, rayBox, 0f, this.transform.GetChild(0).transform.right, rayDistance);
        if(hit.transform != null)
        Debug.Log($"hit.name={hit.transform.name}/{hit.collider}");
        if (hit.collider != null)
        {
            //if (hit.collider != null && hit.collider.tag == "Color_Blue" ||
            //hit.collider != null && hit.collider.tag == "Color_Green" || hit.collider != null && hit.collider.tag == "Color_Red")
            Debug.Log($"~===~ {hit.transform.name}/|{hold}");
            //Debug.Log($"???{hit.transform.parent.name}");
            //Rayが当たって当たったオブジェクトのタグが爆弾だった時 <親オブジェクトがいない場合の処理が必要>

            //&& hit.transform.parent.transform.CompareTag("Enemy")
            //if (hit.collider != null && (hit.transform.parent.transform.CompareTag("Color_Red") ||
            //    hit.transform.parent.transform.CompareTag("Color_Green")  || hit.transform.parent.transform.CompareTag("Color_Blue")))
            //&& (hit.collider.CompareTag("Color_Blue") || hit.collider.CompareTag("Color_Green") || hit.collider.CompareTag("Color_Red"))
            //if (hit.transform.parent != null) 
            //DethWallに親がいないため投げれない =>掴んでいる爆弾がいるか調べる
            if (hit.collider != null && bomb == null)

                {
                    Debug.Log($"123456{hold}");

                    //掴んでいない時
                    if (hold == false )
                    {
                        Debug.Log($"******{hit.transform.name}");

                        thereissutamina = sliderExample.IsStaminaAvailable();
                        if (thereissutamina == true && (hit.transform.parent != null && hit.transform.parent.transform.CompareTag("Enemy")))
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
                    Debug.Log($"=--==-{hold}{hit.transform.name}");
                    //掴んでいる時
                    if (hold == true)
                    {
                        Debug.Log("Throw");
                        Debug.Log($"hithi={hit.transform.gameObject}");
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

            //}
        }


    }
    //爆弾が自爆したとき
    public void SelfDestruct()
    {
        if (bombCollider != null)
            bombCollider.enabled = true;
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
        //Debug.Log(bomb);                                                //スポーンした奴がbombとEnemyAIが入っていない=>入らないと敵が死なない＆飛んでいかない
        //Debug.Log($"AI{boomerAI}");
        if (boomerAI == null) boomerAI = bomb.gameObject.GetComponent<boomEnemyAI>();      //スポーンした奴がnukkエラーを吐く位置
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
        //float playerX = this.transform.GetChild(0).transform.position.x;
        //float playerY = this.transform.GetChild(0).transform.position.y;
        //Debug.Log($"{pMove.inputX}/{pMove.inputY}");
        //if (pMove.inputX != 0 || pMove.inputY != 0)
        //    bomb.transform.position = new Vector3(pMove.inputX + playerX, pMove.inputY + playerY, this.transform.position.z);
        //else if (pMove.inputX == 0 && pMove.inputY == 0)
        //    bomb.transform.position = new Vector3(playerX, playerY, this.transform.position.z);

    }
    /// <summary>
    /// つかんでいる爆弾を探す
    /// </summary>
    private void SearchBomb()
    {
        float search = 10;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); //プレイヤーtag持ちを集める
        foreach (GameObject enemyObject in enemies)      //集めたプレイヤーを探索する
        {
            //特定タグ持ちを探索
            if (enemyObject.CompareTag("Color_Red") || enemyObject.CompareTag("Color_Green") || enemyObject.CompareTag("Color_Blue"))
            {
                float dist = Vector3.Distance(grabPoint.transform.position, enemyObject.transform.position);//プレイヤーとの距離を確認
                if (dist < search)   //一定距離以内なら取得する
                {
                    search = 0;
                    bomb = enemyObject;
                }
                boomerAI = enemyObject.gameObject.GetComponent<boomEnemyAI>();
            }

        }
        if (boomerAI == null && bomb != null) boomerAI = bomb.gameObject.GetComponent<boomEnemyAI>();
    }

    private void OnDrawGizmos()
    {

        //Vector2 direction = this.transform.GetChild(0).transform.right;
        //Vector2 size = new Vector2(0.5f, 0.2f);

        //Vector2 start = grabPoint.position;
        //Vector2 end = start + direction * rayDistance;

        //Gizmos.color = UnityEngine.Color.red;

        //// 開始位置
        //Gizmos.DrawWireCube(start, size);

        //// 終了位置
        //Gizmos.DrawWireCube(end, size);

        //// 上下のライン
        //Vector2 offset = Vector2.Perpendicular(direction) * size.y / 2f;

        //Gizmos.DrawLine(start + offset, end + offset);
        //Gizmos.DrawLine(start - offset, end - offset);
    }

}