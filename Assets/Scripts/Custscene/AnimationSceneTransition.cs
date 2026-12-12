
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimationSceneTransition : MonoBehaviour
{
    public Animator animator;
    public string animationName;
    public string nextScene;

    private bool hasSwitched = false;

    void Start()
    {
        // Play the animation
        animator.Play(animationName);
    }

    void Update()
    {
        // Check if the animation has finished
        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        if (!hasSwitched &&
            stateInfo.IsName(animationName) &&
            stateInfo.normalizedTime >= 1f)
        {
            hasSwitched = true;

            // Load the next scene
            SceneManager.LoadScene(nextScene);
        }
    }
}


