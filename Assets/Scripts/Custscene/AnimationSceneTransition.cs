
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AnimationSceneTransition : MonoBehaviour
{
    void Start()
    {
        // Start a coroutine
        StartCoroutine(WaitForVideo());
    }

    private IEnumerator WaitForVideo(){
        yield return new WaitForSeconds(18f);
        SceneManager.LoadScene(1);
    }
}


