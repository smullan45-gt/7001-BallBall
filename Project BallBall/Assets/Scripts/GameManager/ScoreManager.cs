using UnityEngine;
using System.IO;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int currentScore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        //LoadScore();
        UpdateScore(0);
    }

    public void UpdateScore(int scoreToAdd)
    {
        currentScore += scoreToAdd;
        Debug.Log("SCORE!!! Current Score: " + currentScore);
        UIManager.Instance.scoreText.text = "Score: " + currentScore;
    }

    //PERSISTANT DATA NOT IN USE _ PORTENTIALLY IMPLEMENT NEXT SEMESTER
    /* [System.Serializable]
    class SaveData
    {
        public int highScore;
    }

    public void SaveScore()
    {
        SaveData data = new SaveData();
        data.highScore = currentScore;

        string json = JsonUtility.ToJson(data);
  
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            currentScore = data.highScore;
        }
    } */
}
