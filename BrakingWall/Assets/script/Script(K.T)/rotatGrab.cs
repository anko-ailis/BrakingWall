using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// つかむ位置を回転させる
/// </summary>
public class rotatGrab : MonoBehaviour
{
    private Vector2 GrabRotatPos;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //移動入力を受け取るメソッド  つかみ位置を変更する
    public void OnMove(InputAction.CallbackContext context)
    {
        //移動入力を取得
        GrabRotatPos = context.ReadValue<Vector2>();
        Debug.Log($"Grab{GrabRotatPos}");
        if(GrabRotatPos.x != 0 || GrabRotatPos.y != 0)
        this.transform.localPosition = new Vector3 (GrabRotatPos.x , GrabRotatPos.y , this.transform.position.z);
    }
}
