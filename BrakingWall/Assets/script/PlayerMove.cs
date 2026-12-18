using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] GameObject moveObject; //playerobject
    [SerializeField] wallMove wallMove; // wallMoveクラスの参照
    [SerializeField] private GameObject wallObject;//壁
    [SerializeField] private float movespeed;//移動速度
    [SerializeField] private float walldistance = 10;
    private Rigidbody2D rb;//Rigidbody2Dコンポーネント
    private Vector2 moveInput;//移動入力
    private float wallpositionX; // 壁のX軸 
    public float inputX;
    public float inputY;
    public Vector2 vecPMove;
    private void Start()
    {
        if (moveObject == null) {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject playerTag in enemies)      //集めたプレイヤーを探索する
            {
                moveObject = playerTag;
                Debug.Log($"player={moveObject}");
            }
        }
        //Rigidbody2Dコンポーネントを取得
        rb = moveObject.gameObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (moveObject == null)
        {
            GameObject[] enemt = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject playerTag in enemt)      //集めたプレイヤーを探索する
            {
                moveObject = playerTag;
                Debug.Log($"player={moveObject}");
            }
        }
        if (rb == null) // rbが消えたら入れる
        {
            rb = moveObject.gameObject.GetComponent<Rigidbody2D>();
        }

        //Debug.Log($"wallpos:{wallObject.transform.position.x}/player{this.transform.position.x}");

        //if (wallObject == null)
        //{
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("wall"); //プレイヤーtag持ちを集める
        foreach (GameObject wallTag in enemies)      //集めたプレイヤーを探索する
        {
            wallObject = wallTag;
        }
        wallpositionX = wallObject.transform.position.x;
        //}

        //Debug.Log($"wall:{wallpositionX}, player:{rb.position.x}, sum:{wallpositionX + walldistance}");
        //Debug.Log(rb);
        if (wallpositionX + walldistance >= rb.position.x)
        {

            //移動入力がある場合、プレイヤーを移動させる
            //Vector2 pos = moveInput.normalized * movespeed * Time.fixedDeltaTime;
            //rb.MovePosition(rb.position + pos);
            //Debug.Log($"moveInput{moveInput}"); //InputSystemが反応しているか見る
            //rb.MovePosition(rb.position + (moveInput.normalized * movespeed * Time.fixedDeltaTime));
            moveObject.transform.Translate(moveInput * movespeed * Time.fixedDeltaTime);
        }

        //Debug.Log($"左：{wallpositionX + walldistance},右：{rb.position.x}");
    }


    private void Update()
    {
        if (rb == null) 
        {   
            
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject player in enemies)      //集めたプレイヤーを探索する
            {
                moveObject = player;
                rb = moveObject.gameObject.GetComponent<Rigidbody2D>();
            }
            Debug.Log($"rb = {rb}");
        }
    }

    // === Player Inputコンポーネントから呼び出されるパブリックメソッド ===
    // ※メソッド名はInput Action Editorで設定したアクション名と合わせる必要がある (例: "On" + "Move")

    /// <summary>
    /// Moveアクションが実行されたときにPlayer Inputコンポーネントから呼び出される
    /// </summary>
    /// <param name="context">入力アクションのコンテキスト(状態や値)が渡される</param>
    //移動入力を受け取るメソッド
    public void OnMove(InputAction.CallbackContext context)
    {
        //移動入力を取得
        moveInput = context.ReadValue<Vector2>();
        if (moveInput.x != 0 || moveInput.y != 0)
        {
            inputX = moveInput.x;
            inputY = moveInput.y;
        }

        vecPMove = moveInput;
        //Debug.Log($"moveCall");
    }


}                                                                                                                                    