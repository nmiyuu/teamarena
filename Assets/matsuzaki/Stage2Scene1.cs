using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage2Scene : MonoBehaviour
{
    public void ClickStage2()
    {
        string[] stages =
        {
            "stage‚Q|‚P",
            "stage‚Q|‚Q",
            "stage‚Q|‚R",
            "stage‚Q|‚S",
            "stage‚Q|‚T",
            "stage‚Q|‚U"
        };

        int RandomIndex = Random.Range(0, stages.Length);


        SceneManager.LoadScene(stages[RandomIndex]);
    }
}
