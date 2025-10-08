using TMPro;
using UnityEngine;

public class LevelDisplay : MonoBehaviour
{
    private TMP_Text txt;

    private void Awake() => txt = GetComponent<TMP_Text>();
    private void Update()
    {
        if (Exp.instance != null)
            txt.text = Exp.instance.currentLevel.ToString();
    }
}
