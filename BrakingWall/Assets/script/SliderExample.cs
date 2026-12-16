using UnityEngine;
using UnityEngine.UI;

public class SliderExample : MonoBehaviour
{
    [SerializeField] Slider sutaminaSlider; // スライダー UI の参照
    private float maxsutamina = 100; // スタミナの最大値
    private float currentsutamina; // 現在のスタミナ
    private bool thereissutamina; // スタミナがあるかどうかの判定

    void Start()
    {
        currentsutamina = maxsutamina; // ゲーム開始時に現在のスタミナを最大値に設定
        sutaminaSlider.maxValue = maxsutamina; // スライダーの最大値を設定
        sutaminaSlider.value = currentsutamina; // スライダーの初期値を現在のスタミナに設定
    }
    void Update()
    {
        //Debug.Log($"{currentsutamina} = {currentsutamina + 50 * Time.deltaTime}");
        if (currentsutamina < maxsutamina)   //回復上限の追加
        currentsutamina += 50 * Time.deltaTime; // スタミナを徐々に回復
        sutaminaSlider.value = currentsutamina; // スライダー UI に反映
    }
    public bool IsStaminaAvailable()
    {
        //Debug.Log($"beforスタミナ{currentsutamina}");
        if (currentsutamina >= 50)// スタミナが足りている場合
        {
            currentsutamina -= 50; // スタミナを減少
            thereissutamina = true; // スタミナがあることを示す
        }
        else
        {
            thereissutamina = false; // スタミナが不足していることを示す
        }
        Debug.Log($"afterスタミナ{currentsutamina}");
        return thereissutamina; // スタミナが足りてるかかどうかを返す
    }
}