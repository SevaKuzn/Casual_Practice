using UnityEngine;
using UnityEngine.SceneManagement;


public class RestartLoader : MonoBehaviour
{
    [SerializeField] private GameObject _restartPanel;
    [SerializeField] private AudioSource _btnSound;

    private void Update()
    {
        if (Time.timeScale == 0)
        {
            _restartPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        _btnSound.Play();
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
        _restartPanel.SetActive(false);
    }
}
