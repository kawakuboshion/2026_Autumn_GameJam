using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
[Serializable]
public struct Record_Date
{
    public string Player_Name;
    public float Seconds;
}
[Serializable]
public class Save_Date
{
    public List<Record_Date> Records = new List<Record_Date>();
}
public class Ranking_Control : MonoBehaviour
{
    [Header("ContentParent")]
    [SerializeField] private GameObject _Parent;
    [Header("Object Pool Settings")]
    [SerializeField] private GameObject _Record_Object_Prefab;
    [SerializeField] private ScrollRect _ScrollRect;
    [SerializeField, Range(0.1f, 1f)] private float _ScrollSpeed = 0.5f;
    [SerializeField, Range(1, 100)] private int max_Rank = 10;
    //Recordオブジェクトのリスト
    private readonly List<GameObject> record_Objects = new List<GameObject>();
    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "ranking.json");
    private Save_Date saveData;
    public float Record_Time { get; private set; }
    private void Start()
    {
        saveData = new Save_Date();
        saveData.Records = new List<Record_Date>();
        Load();
        SetRecord();
    }
    private void Update()
    {
        var keyboard = Keyboard.current;
        float next;
        if (keyboard.wKey.isPressed)
        {
            next = Mathf.Clamp01(_ScrollRect.verticalNormalizedPosition + _ScrollSpeed * Time.deltaTime);
        }
        if (keyboard.sKey.isPressed)
        {
            next = Mathf.Clamp01(_ScrollRect.verticalNormalizedPosition - _ScrollSpeed * Time.deltaTime);
        }
    }
    private void SetRecord()
    {
        if (saveData != null && saveData.Records.Count > 0)
        {
            Debug.Log($"ランキングデータを読み込みました。レコード数: {saveData.Records.Count}");
            foreach (Record_Date recordData in saveData.Records)
            {
                //Debug.Log($"プレイヤー名: {recordData.Player_Name}, 記録時間: {recordData.Seconds}");
                Record_Time = Mathf.Max(Record_Time, recordData.Seconds);
                GameObject record_Object = Instantiate(_Record_Object_Prefab, _Parent.transform);
                record_Object.name = $"Record_Object_{recordData.Player_Name}";
                record_Objects.Add(record_Object);
                Record_Object record = record_Object.GetComponent<Record_Object>();
                int rank = saveData.Records.IndexOf(recordData) + 1;
                record.SetRecord(rank, recordData.Player_Name, recordData.Seconds);
            }
            if(saveData.Records.Count < max_Rank)
            {
                for (int i = saveData.Records.Count; i < max_Rank; i++)
                {
                    GameObject record_Object = Instantiate(_Record_Object_Prefab, _Parent.transform);
                    record_Object.name = $"Record_Object_{i + 1}";
                    record_Objects.Add(record_Object);
                    Record_Object record = record_Object.GetComponent<Record_Object>();
                    record.SetRecord(i + 1, record.Player_Name, record.Seconds);
                }
            }
        }
        else
        {
            Debug.LogWarning("ランキングデータが存在しません。デフォルトのランキングを生成します。");
            for (int i = 0; i < max_Rank; i++)
            {
                GameObject record_Object = Instantiate(_Record_Object_Prefab, _Parent.transform);
                record_Object.name = $"Record_Object_{i + 1}";
                record_Objects.Add(record_Object);
                Record_Object record = record_Object.GetComponent<Record_Object>();
                record.SetRecord(i + 1, record.Player_Name, record.Seconds);
            }
        }
    }
    //ランキング更新
    public void UpdateRanking(float time, string player_Name)
    { 
        foreach (GameObject record_Object in record_Objects)
        {
            Record_Object record = record_Object.GetComponent<Record_Object>();
            if (time > record.Seconds)
            {
                int index = record_Objects.IndexOf(record_Object);
                for (int i = max_Rank - 1; i > index; i--)
                {
                    Record_Object next_Record = record_Objects[i - 1].GetComponent<Record_Object>();
                    record_Objects[i].GetComponent<Record_Object>().SetRecord(next_Record.Rank + 1, next_Record.Player_Name, next_Record.Seconds);
                }
                record.SetRecord(index + 1, player_Name, time);
                if (Record_Time < time)
                {
                    Record_Time = time;
                }
                break;
            }
        }
        Save_Date newRecord = new Save_Date();
        foreach (GameObject record_Object in record_Objects)
        {
            Record_Object record = record_Object.GetComponent<Record_Object>();
            newRecord.Records.Add(new Record_Date { Player_Name = record.Player_Name, Seconds = record.Seconds });
        }

        Save(newRecord);
    }
    private void Save(Save_Date saveData)
    {
        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(SaveFilePath, json);
            Debug.Log($"ランキングデータを保存しました: {SaveFilePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"ランキングデータの保存中に「IO例外」が発生しました: {e.Message}");
        }
        catch (UnauthorizedAccessException e)
        {
            Debug.LogError($"ランキングデータの保存中に「不正アクセス例外」が発生しました: {e.Message}");
        }
    }
    private void Load()
    {
        if(!File.Exists(SaveFilePath))
        {
            Debug.LogWarning($"ランキングデータファイルが見つかりません: {SaveFilePath}");
            return;
        }

        try
        {
            string json = File.ReadAllText(SaveFilePath);
            Save_Date loadedData = JsonUtility.FromJson<Save_Date>(json);

            if(loadedData != null && loadedData.Records != null)
            {
                saveData = loadedData;
                saveData.Records.Sort((a, b) => b.Seconds.CompareTo(a.Seconds));
            }
            else
            {
                Debug.LogWarning("読み込まれたランキングデータがnullであるか、レコードが存在しません。");
            }
        }
        catch (IOException e)
        {
            Debug.LogError($"ランキングデータの読み込み中に「IO例外」が発生しました: {e.Message}");
        }
        catch (UnauthorizedAccessException e)
        {
            Debug.LogError($"ランキングデータの読み込み中に「不正アクセス例外」が発生しました: {e.Message}");
        }
        catch(ArgumentException e)
        {
            Debug.LogError($"ランキングデータの読み込み中に発生した引数例外: {e.Message}");
        }
    }
    public void ClearRanking()
    {
        saveData.Records.Clear();
        foreach (GameObject record_Object in record_Objects)
        {
            Record_Object record = record_Object.GetComponent<Record_Object>();
            record.SetRecord(record.Rank, record.Player_Name, 0f);
        }
        Save(saveData);
    }
}