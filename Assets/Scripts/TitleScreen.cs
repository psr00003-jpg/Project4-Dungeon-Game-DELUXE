using Unity.VisualScripting;
using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject difficultyScreen;
    void Start() //Prevents the titlescreen being visible and difficulty text going back to normal on other levels than 1
    {
        if (GameManager.Instance.currentLevel != 1)
        {
            titleScreen.SetActive(false);
            difficultyScreen.SetActive(false);

            GameObject uicanvas = GameObject.FindGameObjectWithTag("UICanvas");
            if (uicanvas != null)
            {
                GameHUD gamehud = uicanvas.GetComponent<GameHUD>();
                if (gamehud != null)
                {
                    gamehud.UpdateDifficultyText();
                }
            }
        }
    }

    public void Play() //Connect to title screen play button that sets the titlescreen ui visibility to false
    {
        if (difficultyScreen != null && titleScreen != null)
        {
            difficultyScreen.SetActive(true);
            titleScreen.SetActive(false);
        }
    }

    public void Easy() //Easy
    {
        print("Easy Selected.");
        GameManager.Instance.difficulty = "Easy";
        changedifficultystats(0.75f, 0.875f, 0.75f, 0.875f);
    }
    public void Normal() //Normal
    {
        print("Normal Selected.");
        GameManager.Instance.difficulty = "Normal";
        changedifficultystats(1f, 1f, 1f, 1f);
    }
    public void Hard() //Hard
    {
        print("Hard Selected.");
        GameManager.Instance.difficulty = "Hard";
        changedifficultystats(1.5f, 1.25f, 1.5f, 1.25f);
    }
    public void Pro() //Pro
    {
        print("Pro Selected.");
        GameManager.Instance.difficulty = "Pro";
        changedifficultystats(2f, 1.5f, 2f, 1.5f);
    }

    private void changedifficultystats(float hp, float speed, float damage, float upgrade)
    {
        GameManager.Instance.enemyhpmulti = hp;
        GameManager.Instance.enemyspeedmulti = speed;
        GameManager.Instance.enemydamagemulti = damage;
        GameManager.Instance.upgradecostmulti = upgrade;

        if (difficultyScreen != null)
        {
            difficultyScreen.SetActive(false);
        }
    }
}
