using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; //これ必須です

public class Scene : MonoBehaviour
{

    [SerializeField]private string _goalScene;  //シーン名を記述
    [SerializeField] private UnityEditor.SceneAsset chengrSceneAssets;
    private string sceneName;
    void Start()
    {
        sceneName = chengrSceneAssets.name;
        Debug.Log($"{sceneName}::{chengrSceneAssets.name}");
    }
    public void SceneChange()
    {
        Debug.Log("asdw");
        SceneManager.LoadScene(sceneName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            //if(_goalScene != null)
            //    SceneManager.LoadScene(_goalScene);
            //else
                SceneManager.LoadScene(sceneName);
        }
    }
}