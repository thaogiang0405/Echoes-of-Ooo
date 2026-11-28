
using UnityEngine;
using System.Collections;

public class PlayerDeathMenu : MonoBehaviour
{
    [Header("Menu khi Player chet")]
    [SerializeField] private GameObject menuBoard;

    [Header("Thoi gian cho")]
    [SerializeField] private float deathDelay = 2f;

    [Header("Tam dung game khi hien menu")]
    [SerializeField] private bool pauseGame = true;

    private bool isDead = false;

    // Ham duoc goi khi Player chet
    public void OnPlayerDeath()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("PLAYER DEATH: Bat dau goi MenuBoard!");

        StartCoroutine(ShowMenuAfterDeath());
    }

    // Doi animation chet roi hien MenuBoard
    private IEnumerator ShowMenuAfterDeath()
    {
        yield return new WaitForSecondsRealtime(deathDelay);

        if (menuBoard != null)
        {
            menuBoard.SetActive(true);

            Debug.Log("PLAYER DEATH: MenuBoard da hien!");
        }
        else
        {
            Debug.LogError(
                "PLAYER DEATH: Chua gan MenuBoard trong Inspector!",
                this
            );
        }

        if (pauseGame)
        {
            Time.timeScale = 0f;
        }
    }

    // TEST THU CONG TRONG INSPECTOR
    [ContextMenu("TEST SHOW MENU")]
    private void TestShowMenu()
    {
        if (Application.isPlaying)
        {
            OnPlayerDeath();
        }
        else
        {
            Debug.LogWarning(
                "Hay nhan Play truoc khi TEST SHOW MENU!"
            );
        }
    }
}
