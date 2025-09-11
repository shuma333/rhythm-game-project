using UnityEngine;

public class RhythmManager : MonoBehaviour
{
    [Header("音楽設定")]
    public AudioSource audioSource;
    public float bpm = 120f; // BPM（1分間の拍数）
    
    [Header("デバッグ用")]
    public bool showDebugInfo = true;
    
    // プライベート変数
    private float beatInterval; // 1拍の時間（秒）
    private float songPosition; // 楽曲の現在位置
    private float lastBeatTime; // 最後の拍のタイミング
    private int beatCount = 0; // 拍数カウント
    
    void Start()
    {
        // BPMから1拍の時間を計算（60秒 ÷ BPM）
        beatInterval = 60f / bpm;
        
        // AudioSourceが設定されていない場合は自動取得
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
            
        // 音楽を再生
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
    
    void Update()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            // 現在の楽曲位置を取得（高精度）
            songPosition = (float)AudioSettings.dspTime - audioSource.time;
            
            // 拍のタイミングをチェック
            CheckBeat();
        }
    }
    
    void CheckBeat()
    {
        // 次の拍のタイミングを計算
        float nextBeatTime = beatCount * beatInterval;
        
        // 拍のタイミングに達した場合
        if (songPosition >= nextBeatTime)
        {
            OnBeat();
            beatCount++;
        }
    }
    
    // 拍のタイミングで呼ばれる関数
    void OnBeat()
    {
        if (showDebugInfo)
        {
            Debug.Log($"Beat! #{beatCount} at {songPosition:F2}秒");
        }
        
        // ここに拍に合わせた処理を書く
        // 例：ノート生成、エフェクト再生など
        
        // 簡単な視覚的フィードバック
        CreateBeatEffect();
    }
    
    // 拍に合わせた簡単なエフェクト
    void CreateBeatEffect()
    {
        // 画面を少し光らせる効果（後で改善予定）
        Debug.Log("✨ Beat Effect!");
    }
    
    // 現在の拍番号を取得
    public int GetCurrentBeat()
    {
        return beatCount;
    }
    
    // 次の拍までの時間を取得
    public float GetTimeTillNextBeat()
    {
        float nextBeatTime = beatCount * beatInterval;
        return nextBeatTime - songPosition;
    }
    
    // 現在のBPMを変更
    public void SetBPM(float newBPM)
    {
        bpm = newBPM;
        beatInterval = 60f / bpm;
    }
}
