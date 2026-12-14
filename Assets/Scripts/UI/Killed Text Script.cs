using UnityEngine;
using TMPro;

public class KilledTextScript : MonoBehaviour
{
    //Variables
    TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = "You were killed by a "+ MonsterKill.killer;
    }


}
