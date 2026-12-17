using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// つかむ位置を回転させる
/// </summary>
public class rotatGrab : MonoBehaviour
{
    PlayerMove playerMove;
    private Vector2 GrabRotatPos;
    void Start()
    {
        playerMove = this.transform.root.GetComponent<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerMove.inputX != 0 || playerMove.inputY != 0)
        this.transform.localPosition = new Vector3 (playerMove.inputX/2, playerMove.inputY/2, this.transform.position.z);
    }

    //移動入力を受け取るメソッド  つかみ位置を変更する=>入力の値を参照して回すよう変更したため不必要
    public void OnMove(InputAction.CallbackContext context)
    {
        //移動入力を取得
        GrabRotatPos = context.ReadValue<Vector2>();
        //Debug.Log($"Grab{GrabRotatPos}");

    }
}
