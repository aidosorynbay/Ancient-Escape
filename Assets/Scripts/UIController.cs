using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI distanceTraveledValue;
    [SerializeField] GameObject canvas;
    [SerializeField] Player player;
    [SerializeField] GameObject overAudio;
    public void RestartGame()
    {
        // Debug.Log("Game restart successful.");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void ShowGameOverScreen()
    {
        canvas.SetActive(true);
        // player.gameObject.GetComponent<Transform>().enabled = false;
        Time.timeScale = 0;
        overAudio.SetActive(false);
        // distanceTraveledValue.text = player.distanceTraveled.ToString("0.0");
        distanceTraveledValue.text = player.coinsCollected.ToString();
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Mouse1))
        // {
        //     ShowGameOverScreen();
        // }
        // if (player.transform.position.y < -10)
        // {
        //     ShowGameOverScreen();
        // }
    }
}
