using System.Collections;
using UnityEngine;

public class SkillBuff : MonoBehaviour
{
    [SerializeField] public string skillID;
    [SerializeField] private int damageIncrease = 1;
    [SerializeField] private float buffDuration = 15f;
    [SerializeField] public float cooldown = 0f;
    private bool active;

    public void Activate(PlayerController player)
    {
        if (active) return;
        StartCoroutine(BuffRoutine(player));
    }

    private IEnumerator BuffRoutine(PlayerController player)
    {
        active = true;
        int original = player.damage;
        player.damage += damageIncrease;

        yield return new WaitForSeconds(buffDuration);

        player.damage = original;
        gameObject.SetActive(false);
        active = false;
    }
    public void OnBuffAnimationEnd()
    {
        gameObject.SetActive(false);
    }

}
