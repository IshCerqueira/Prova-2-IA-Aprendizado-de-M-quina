using UnityEngine;

public class SceneOnAndOff : MonoBehaviour
{
    
    [SerializeField] GameObject object1;
    [SerializeField] GameObject object2;

    public void SceneOn()
    {
    object1.SetActive(true);
    object2.SetActive(false);
    }

    public void SceneOff()
    {
    object1.SetActive(false);
    object2.SetActive(true);
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
