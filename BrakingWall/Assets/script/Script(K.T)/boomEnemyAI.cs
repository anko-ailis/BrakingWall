using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class boomEnemyAI : MonoBehaviour
{
    [Tooltip("プレイヤーを判断するためのの変数。" +
        "何も入れなくて大丈夫だけど心配なら入れてください")]
    [SerializeField] private ToHold toHold; //toHoldクラスの参照
    [SerializeField] private GameObject playerObject;   //プレイヤー
    [SerializeField] private float moveSpeed;           //移動速度
    [SerializeField] private float destroyCountoTime;   //爆発までの時間
    //[SerializeField] private float fireBomRenge;        //点火までの距離
    [Tooltip("感知範囲　2以下だと常時追ってきます")]
    [SerializeField] private float perceptionRange;     //敵がプレイヤーを見つけられる範囲(現在敵のサイズは2)
    [Tooltip("対応したテキストを入れてください")]
    [SerializeField] private TextMeshProUGUI textMesh;  //時間表示のためのテキスト
    [SerializeField] private GameObject explosionDamegEfect;//爆発エフェクト
    [SerializeField] private GameObject explosionNoDamegEfect;//爆発エフェクト
    [SerializeField] private string tagColor;
    [SerializeField] private GameObject textObject;
    private GameObject holdbomb;                          //つかまれた爆弾の名前
    private bool playerInRange= false;
    private float countTimere = 0;
    private bool Hold = false;                          //つかまれたか
    private bool fireBom = false;                       //カウントダウン開始までの距離
    private bool existencePlayer;
    private bool hitWall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform textA = this.transform.GetChild(0).gameObject.transform;  //子供のキャンバスを取得（予定）
        if (toHold == null)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject playerObject in enemies)      //集めたプレイヤーを探索する
            {
                Debug.Log("enemies" + enemies[0].name);
                toHold = playerObject.transform.parent.gameObject.GetComponent<ToHold>();
            }
        }
        if (textMesh == null)   //テキストボックスが入っていなかったら入れる
        {

            //Debug.Log($"{textA.GetChild(0).GetComponent<TextMeshProUGUI>()}");
            textMesh = textA.GetChild(0).GetComponent<TextMeshProUGUI>();   //子供の子供(テキストボックス)を入れる
            //textMesh = this.gameObject.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.TextMeshProUGUI;
        }
        //Debug.Log(destroyCountoTime.ToString());
        textMesh.text = destroyCountoTime.ToString();
        hitWall = false;
    }

    // Update is called once per frame
    void Update()
    {
            SearchPalyerObject();
            //if (playerObject == null) SelfDestruct();
        //Debug.Log(playerInRange+ "[][]" + Hold);
        if(Hold == false && playerInRange)
        {
            Vector3 direction;
            //プレイヤーとの距離の計算

            if (playerObject != null)
            {
                direction = (playerObject.transform.position - this.transform.position);  //向きの計算
                this.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);       // ここで向きたい方向に回転させてます
                                                                                                  //Debug.Log(this.gameObject.name + playerDistance + "" + this.transform.rotation);
                this.transform.position = Vector3.MoveTowards(this.transform.position, playerObject.transform.position, moveSpeed / 100);    //プレイヤー方向に直進
            }
            else 
            {
                direction = new Vector3(0, 0, 0);
            }
            if(existencePlayer)
            {


            }
        }
        //対象がいれば点火、いなければ自爆
        if (playerObject != null)
        {
            //距離が近くなると爆弾君が点火する
            if (Vector3.Distance(transform.position, playerObject.transform.position) < perceptionRange)
            {
                fireBom = true;
            }
        }
        //動きの一時停止(つかまれたら動かない)
        if (fireBom)
        {
                countTimere += Time.deltaTime;
            if (countTimere > destroyCountoTime)
            {
                SelfDestruct();
            }
            //Debug.Log(countTimere);
            //テキストを生み出す
            //if (textMesh.text == null) { }
            //Instantiate(textObject,0 ,0);
            //Debug.Log((destroyCountoTime - Mathf.Floor(countTimere)).ToString());
            textMesh.text = (destroyCountoTime - Mathf.Floor(countTimere)).ToString();
             
        }
        //捕まれた状態のテスト用
        if (Input.GetKey(KeyCode.P))
            Hold = true;
        else
            Hold = false;
    }

    /// <summary>
    /// 自爆プログラム
    /// </summary>
    public void SelfDestruct()
    {
        //Debug.Log("自爆するしかねぇ");
        //Debug.Log(Hold);
        //捕まっていないとダメージあり、捕まっていたらダメージなし
        if(!Hold || !hitWall)
        {
            //Debug.Log("yesDameg");
            Instantiate(explosionDamegEfect, this.gameObject.transform.position, explosionDamegEfect.transform.rotation);
        }
        else
        {
            //Debug.Log("noDameg");
            Instantiate(explosionNoDamegEfect, this.gameObject.transform.position, explosionNoDamegEfect.transform.rotation);
        }
        //掴まれている爆弾の時
        if (this.gameObject == holdbomb)
        {

            //Debug.Log("おしえたよ");
            toHold.SelfDestruct();//自爆したことをtoHoldに教える
        }
        Destroy(this.gameObject);
    }
    /// <summary>
    /// プレイヤーの探索
    /// </summary>
    private void SearchPalyerObject()
    {
        //Hold = true;
        //playerObject = serchTag(gameObject, "Enemy");

        //テスト
        // "Enemy"タグのオブジェクトを全取得
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player");

        playerObject = null;           // 一番近いオブジェクトを入れる変数
        float minDistance = Mathf.Infinity;  // 最小距離（最初は無限大にしておく）(Mathf.Infinityを書き換えて感知範囲をどうにかする)
        if (perceptionRange < 2 && playerObject == null) 
        {
            minDistance = Mathf.Infinity;  // 感知範囲（最初は無限大にしておく）(Mathf.Infinityを書き換えて感知範囲をどうにかする)

            //Debug.Log(minDistance); 
        }
        else 
        {
            minDistance = perceptionRange;  // 感知範囲
            //Debug.Log(minDistance);
        }
        //playerタグ持ちをリストで並べる いなければ自爆
        foreach (GameObject player in enemies)
        {
            if (player != null) existencePlayer = true;
            else existencePlayer = false;
                // 自分（this）とplayerの距離を計算
                float dist = Vector3.Distance(transform.position, player.transform.position);
            if(dist < Mathf.Infinity)
            {
                playerObject = player;
                //Debug.Log("[playerObject]" + playerObject+ "[player]" + player);
            }
            // これまでの最小距離より近ければ更新する
            if (dist < minDistance)
            {
                if (player == null && playerObject == null)
                {
                    SelfDestruct();
                }
                minDistance = dist;
                playerObject = player;
                playerInRange = true;
            }
            else if(gameObject == null) playerInRange = false;

            //Debug.Log(this.name +playerInRange);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //壊れる壁かつ指定した色だとお互い壊れる
        if(collision.gameObject.transform.parent!= null &&collision.gameObject.transform.parent.CompareTag("Brake_wall"))
        {
            //Debug.Log("parentr"+ collision.gameObject.transform.parent.tag);
            if (collision.gameObject.CompareTag(tagColor))
            {
                hitWall = true;
                Destroy(collision.gameObject);
                SelfDestruct();
                Debug.Log("noDestoroy");
            }
        }

    }
    //爆弾を持っているかを教えてもらう
    public void Holdbombhandover(bool newhold)
    {
        Hold = newhold;
        //Debug.Log("Holdbombhandover" + Hold);
    }
    public void Holdbombnamehandover(GameObject newbonb)
    {
        holdbomb = newbonb;
    }

    //foreach (変数 現在値 in 探索する配列)

    //private Transform GetDeepestChild(Transform parent)     //子供の深さを調べる
    //{
    //    if (parent.childCount == 0)
    //        return parent;

    //    // 最初の子を基準に最深を探索
    //    Transform deepest = parent.GetChild(0);

    //    foreach (Transform child in parent)
    //    {
    //        Transform d = GetDeepestChild(child);
    //        // より深い階層なら更新
    //        if (GetDepth(d) > GetDepth(deepest))
    //            deepest = d;
    //    }

    //    return deepest;
    //}
    //private int GetDepth(Transform trans)
    //{
    //    int depth = 0;
    //    while (trans.childCount != null)
    //    {
    //        depth++;
    //        trans = trans.parent;
    //    }
    //    return depth;
    //}
}
