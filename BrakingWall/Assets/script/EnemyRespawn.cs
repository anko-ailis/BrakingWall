using UnityEngine;
using System.Collections;
using System.Threading;

public class EnemyRespawn : MonoBehaviour
{

    [SerializeField] public GameObject dummyEnemyPrefab;    //生み出す敵
    [SerializeField] public Transform enemyParent;           //育ての親
    [SerializeField] private GameObject destroyerWall;  //壁
    private GameObject dummyenemy;
    public float speed = 10f;
    [SerializeField] public float spawnTime = 2f;

    private float timer;

    private void Update()
    {
        
        if(dummyenemy == null)//
        {
            timer += Time.deltaTime;
        }
        if (timer >= spawnTime && dummyenemy == null)
        {
            Respawn();
            timer = 0;
        }
        //Respawn();
        if (enemyParent ==null)
        {
            enemyParent = transform.Find("EnemySpawner");
        }
        if(destroyerWall == null)
        {
            destroyerWall = GameObject.Find("Deathwall");
        }
        if(destroyerWall.transform.position.x > this.transform.position.x)  //壁を過ぎたら動かなくする
        {
            Destroy(dummyenemy); 
            gameObject.SetActive(false);
        }
    }
    // 敵がいなくなったときに呼び出す
    public void Respawn()
    {   //敵のスポーン
        dummyenemy = Instantiate(
          dummyEnemyPrefab,
          this.transform.position,
          this.transform.rotation
      );
        dummyenemy.transform.SetParent(enemyParent);    //子供にする
        //Debug.Log(dummyenemy);
        Rigidbody2D rb = dummyenemy.GetComponent<Rigidbody2D>();


        rb.gravityScale = 0;
        //rb.linearVelocity = Vector2.right * speed;
    }

    //// リスポーンまでの時間
    //public float respawnTime = 3f;

    //// 敵の最初の位置
    //private Vector3 startPosition;

    //// 敵の最初の回転
    //private Quaternion startRotation;

    //// Rigidbody2D
    //private Rigidbody2D rb;

    //// 復活中かどうか
    //private bool isRespawning = false;

    //void Start()
    //{
    //    // 最初の位置を保存
    //    startPosition = transform.position;

    //    // 最初の回転を保存
    //    startRotation = transform.rotation;

    //    // Rigidbody2Dを取得
    //    rb = GetComponent<Rigidbody2D>();
    //}

    //=================================================================
    
    //IEnumerator RespawnCoroutine()
    //{
    //    // 3秒待つ
    //    yield return new WaitForSeconds(respawnTime);

    //    // 元の位置に戻す
    //    transform.position = startPosition;

    //    // 元の回転に戻す
    //    transform.rotation = startRotation;

    //    // 速度をリセット
    //    if (rb != null)
    //    {
    //        rb.linearVelocity = Vector2.zero;
    //        rb.angularVelocity = 0f;
    //    }

    //    // 敵を復活させる
    //    gameObject.SetActive(true);

    //    isRespawning = false;
    //}
}




