using UnityEngine;
using UnityEngine.UI;
using UnitEye;

public class BlackOut : MonoBehaviour
{
    [SerializeField] private GameObject blackOut;

    void Update()
    {
        bool blinking = UnitEyeAPI.IsBlinking();

       // Debug.Log("BlackOut Update: " + blinking);

        blackOut.SetActive(blinking);
    }
}
