using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlowToExplodeTap : MonoBehaviour
{
    public enum DifficultyLevel { Easy, Medium, Hard }

    [Header("Input")]
    public string key = "a";

    [Header("Balloon Visual")]
    public float maxScale = 3f;

    [Header("Difficulty (Press Counts)")]
    public DifficultyLevel difficulty = DifficultyLevel.Easy;
    public int pressesEasy = 20;
    public int pressesMedium = 30;
    public int pressesHard = 30;

    [Header("Hard Mode Leak Settings")]
    [Tooltip("困难模式每秒漏掉的按键等效次数（基础值）")]
    public float hardLeakPressesPerSecond = 10.0f;

    [Range(1f, 5f)]
    public float leakStrength = 2.5f;   // ⬆️ 加大漏气强度
    [Range(0.1f, 0.5f)]
    public float leakCapRatio = 0.35f;  // ⬆️ 放宽最大漏气上限

    private int requiredPresses;
    private float pressUnits;
    private Vector3 startScale;
    private bool exploded = false;

    private SpriteRenderer spriteRenderer;
    private ParticleSystem popFX;

    void Start()
    {
        startScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
        popFX = transform.Find("PopFX")?.GetComponent<ParticleSystem>();

        ConfigureDifficulty();
        UpdateVisual();
    }

    void Update()
    {
        if (exploded) return;

        if (difficulty == DifficultyLevel.Hard && pressUnits > 0f)
        {
            float ratio = pressUnits / requiredPresses;
            float scaleFactor = Mathf.Lerp(1f, 4f, ratio);  // ⬅️ 气球越大，leak 越强
            float leakRate = hardLeakPressesPerSecond * scaleFactor * leakStrength;
            float maxLeak = pressUnits * leakCapRatio;
            leakRate = Mathf.Min(leakRate, maxLeak);

            pressUnits -= leakRate * Time.deltaTime;
            if (pressUnits < 0f) pressUnits = 0f;
        }

        if (Input.GetKeyDown(key))
        {
            pressUnits += 1f;

            if (pressUnits >= requiredPresses)
            {
                exploded = true;

                if (spriteRenderer != null)
                    spriteRenderer.enabled = false;

                if (popFX != null)
                {
                    var main = popFX.main;
                    main.useUnscaledTime = true;
                    popFX.Play();
                }

                FindObjectOfType<GameJudge>()?.OnPlayerExploded(this);
            }
        }

        UpdateVisual();
    }

    private void ConfigureDifficulty()
    {
        switch (difficulty)
        {
            case DifficultyLevel.Easy:
                requiredPresses = Mathf.Max(1, pressesEasy);
                hardLeakPressesPerSecond = 0f;
                break;
            case DifficultyLevel.Medium:
                requiredPresses = Mathf.Max(1, pressesMedium);
                hardLeakPressesPerSecond = 0f;
                break;
            case DifficultyLevel.Hard:
                requiredPresses = Mathf.Max(1, pressesHard);
                if (hardLeakPressesPerSecond <= 0f)
                    hardLeakPressesPerSecond = 10.0f;
                break;
        }

        pressUnits = Mathf.Clamp(pressUnits, 0f, requiredPresses);
    }

    private void UpdateVisual()
    {
        float progress = (requiredPresses > 0) ? Mathf.Clamp01(pressUnits / requiredPresses) : 0f;
        float baseScale = startScale.x;
        float target = Mathf.Lerp(baseScale, maxScale, progress);
        transform.localScale = Vector3.one * target;
    }

    public void ResetBalloon()
    {
        exploded = false;
        pressUnits = 0f;
        transform.localScale = startScale;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (popFX != null)
            popFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void SetDifficultyByName(string level)
    {
        if (string.IsNullOrEmpty(level)) return;

        switch (level.ToLower())
        {
            case "easy": difficulty = DifficultyLevel.Easy; break;
            case "medium": difficulty = DifficultyLevel.Medium; break;
            case "hard": difficulty = DifficultyLevel.Hard; break;
            default: difficulty = DifficultyLevel.Medium; break;
        }

        ConfigureDifficulty();
        UpdateVisual();
    }

    public void SetKey(string newKey)
    {
        if (!string.IsNullOrEmpty(newKey))
            key = newKey;
    }

    public bool IsExploded() => exploded;

    public float GetProgress() =>
        (requiredPresses > 0) ? Mathf.Clamp01(pressUnits / requiredPresses) : 0f;

    public void SetHardLeak(float pressesPerSecond)
    {
        hardLeakPressesPerSecond = Mathf.Max(0f, pressesPerSecond);
    }
}
