using UnityEngine;
using UnityEngine.UI;

public class LoseAreaScript : MonoBehaviour
{
    public GameObject UI_GameOver_Collection;
    public Text passedRoundCountText;
    public GameObject GamePlayManager;

    int passedRounds;
    private void OnCollisionEnter(Collision collision)
    {
        passedRounds = GamePlayManager.GetComponent<EventController>().round;
        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0;

            UI_GameOver_Collection.SetActive(true);
            passedRoundCountText.text = "Passed " + passedRounds.ToString() + " rounds";
        }
    }
}
