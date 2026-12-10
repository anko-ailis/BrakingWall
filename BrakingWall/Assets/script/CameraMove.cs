using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private GameObject player; // プレイヤーのオブジェクト
    [SerializeField] private GameObject wallPos;// カメラの移動速度
    //[SerializeField] private float cameramoveSpeed = 0.5f;// カメラの移動速度
    [SerializeField] private float cameraMaxUpn = 5; // カメラのY軸の上限
    [SerializeField] private float cameraMixDown = -5; // カメラのY軸の下限
    [SerializeField] private GameObject playerFather;   //プレイヤーの親オブジェクト
    private float camerapositionX; // カメラのX軸
    private float camerapositionY; // カメラのY軸

    void Start()
    {
        if (player == null)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
            foreach (GameObject playerObject in enemies)      //集めたプレイヤーを探索する
            {
                player = playerObject;
            }
        }

        camerapositionX = gameObject.transform.position.x;

    }
    void Update()
    {
        if (player == null)
        {
            //Debug.Log($"player = null{player}");

            player = playerFather.transform.GetChild(0).gameObject;

            //Debug.Log(player);
            //foreach (GameObject playerObject in enemies)      //集めたプレイヤーを探索する
            //{

            //    Debug.Log($"sarch.{playerObject}:player.{player}");
            //    //player = playerObject;
            //}
        }
        //GameObject[] enemies = GameObject.FindGameObjectsWithTag("Player"); //プレイヤーtag持ちを集める
        //Debug.Log(enemies);
        //if (player != enemies[0])
        //{
        //    player = enemies[0];
        //}

        //Debug.Log($"player.{player}: camera.{cameraMaxUpn}");
        if (player.transform.position.y > cameraMaxUpn)
        {
            camerapositionY = cameraMaxUpn;
        }
        else if (player.transform.position.y < cameraMixDown)
        {
            camerapositionY = cameraMixDown;
        }
        else
        {
            camerapositionY = player.transform.position.y;
        }
        camerapositionX =  wallPos.transform.position.x + 8;
        this.transform.position = new Vector3(camerapositionX, camerapositionY, -10); // カメラの位置をプレイヤーの位置に合わせる


    }
}
