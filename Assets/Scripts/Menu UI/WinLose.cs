using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLose : MonoBehaviour
{

    [SerializeField] AudioSource playSound;
    bool isTransitioning = false;

    public IEnumerator OnPlaySelect(string level)
    {
        playSound.Play(0);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(level);
    }
    public void Update() {
        if (Input.GetButtonDown("Select") && ! isTransitioning) 
        {
            isTransitioning = true;
            StartCoroutine(OnPlaySelect("MainMenu"));
        }
    }
}
