using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class HighScoreTable : MonoBehaviour
{
    [SerializeField] 
    string highscoreFile = "scores.txt";

    struct HighScoreEntry
    {
        public int score;
        public string name;
    }

    List<HighScoreEntry> allScores = new List<HighScoreEntry>();

    // Start is called before the first frame update
    void Start()
    {
        LoadHighScoreTable();
        SortHighScoreTable();
        CreateHighScoreText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

public void LoadHighScoreTable()
{
    allScores.Clear(); 

    if (!File.Exists(highscoreFile))
    {
        Debug.LogWarning("High score file not found, creating new one.");
        File.WriteAllText(highscoreFile, ""); 
        return;
    }

    using (TextReader file = File.OpenText(highscoreFile))
    {
        string text = null;
        while ((text = file.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(text)) continue; 

            string[] splits = text.Split(' ');
            if (splits.Length != 2)
            {
                Debug.LogWarning("Invalid line in high score file: " + text);
                continue;
            }

            HighScoreEntry entry;
            entry.name = splits[0];
            
            if (!int.TryParse(splits[1], out entry.score))
            {
                Debug.LogWarning("Invalid score value in high score file: " + text);
                continue;
            }

            allScores.Add(entry);
        }
    }
}


    [SerializeField]
    Font scoreFont;

void CreateHighScoreText()
{
    int scoresToShow = Mathf.Min(allScores.Count, 10); 
    float verticalSpacing = 5f;

    for (int i = 0; i < scoresToShow; ++i)
    {
        GameObject o = new GameObject("ScoreEntry_" + i);
        o.transform.SetParent(transform, false); 

        Text t = o.AddComponent<Text>();
        t.text = $"{allScores[i].name}   {allScores[i].score}";
        t.font = scoreFont;
        t.fontSize = 20;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.black;
        

        RectTransform rect = o.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(600, 50);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        rect.anchoredPosition = new Vector2(0, -i * verticalSpacing);
    }
}


    public void SortHighScoreTable()
    {
        allScores.Sort((x, y) => y.score.CompareTo(x.score));
    }

    public void SaveNewScore(string playerName, int score)
    {
        using (StreamWriter file = File.AppendText(highscoreFile))
        {
            file.WriteLine(playerName + " " + score);
        }

        RefreshHighScores();
    }

    public void RefreshHighScores()
{
    allScores.Clear();

    foreach (Transform child in transform)
    {
        Destroy(child.gameObject);
    }

    LoadHighScoreTable();
    SortHighScoreTable();
    CreateHighScoreText();
}

}

