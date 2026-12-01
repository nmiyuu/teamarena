using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage1Scene : MonoBehaviour
{
    public void ClickStage1()
    {
        string[] stages =
        {
            "stage‚P|‚P",
            "stage‚P|‚Q",
            "stage‚P|‚R",
            "stage‚P|‚S",
            "stage‚P|‚T",
            "stage‚P|‚U"
        };

        int RandomIndex = Random.Range(0, stages.Length);


        SceneManager.LoadScene(stages[RandomIndex]);
    }
}
