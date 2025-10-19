using UnityEngine;
using TMPro;

public class GameJudge : MonoBehaviour
{
    [Header("Players")]
    public BlowToExplodeTap player1;
    public BlowToExplodeTap player2;

    [Header("Win UI")]
    public GameObject winPanel;         // 胜利提示框面板
    public TextMeshProUGUI winText;     // 面板里的文字

    private bool finished = false;
    private string winner = "None";     // "P1" / "P2" / "None"

    void Awake()
    {
        // 启动时隐藏提示框 + 清空文字
        if (winPanel != null) winPanel.SetActive(false);
        if (winText != null) winText.text = "";
    }

    /// <summary>
    /// 玩家气球爆炸时被调用
    /// </summary>
    public void OnPlayerExploded(BlowToExplodeTap who)
    {
        if (finished) return;
        finished = true;

        // 判断胜者
        if (who == player1) winner = "P1";
        else if (who == player2) winner = "P2";
        else winner = "None";

        // 生成提示文字
        string msg = (winner == "P1") ? "P1 Victory!" : "P2 Victory!";

        // ⚠ 先显示提示框，再设置文字（否则可能刷新不出）
        if (winPanel != null) winPanel.SetActive(true);
        if (winText != null) winText.text = msg;

        // 游戏暂停
        Time.timeScale = 0f;
        Debug.Log($"🏁 Winner: {winner}");
    }

    /// <summary>
    /// 重置一局：恢复气球，隐藏提示框，恢复时间
    /// </summary>
    [ContextMenu("🔁 Reset Game")]
    public void ResetGame()
    {
        finished = false;
        winner = "None";

        if (player1 != null) player1.ResetBalloon();
        if (player2 != null) player2.ResetBalloon();

        if (winPanel != null) winPanel.SetActive(false);
        if (winText != null) winText.text = "";

        Time.timeScale = 1f;

        Debug.Log("🔄 Game reset.");
    }

    /// <summary>
    /// 开始一局（等于 Reset 再继续）
    /// </summary>
    [ContextMenu("▶ Start Game")]
    public void StartGame()
    {
        ResetGame();
        Debug.Log("▶ Game started.");
    }

    /// <summary>
    /// 获取胜利者："P1" / "P2" / "None"
    /// </summary>
    public string GetWinner()
    {
        return winner;
    }

    /// <summary>
    /// 设置两个玩家的难度（从外部菜单调用）
    /// </summary>
    public void SetDifficultyAll(string level)
    {
        if (player1 != null) player1.SetDifficultyByName(level);
        if (player2 != null) player2.SetDifficultyByName(level);
        Debug.Log($"🛠 Difficulty set to {level}");
    }

    // ========= 👇 快捷菜单（右键点击脚本） =========

    [ContextMenu("⚙ Set Difficulty (Easy)")]
    public void SetDifficultyEasy()
    {
        SetDifficultyAll("easy");
    }

    [ContextMenu("⚙ Set Difficulty (Medium)")]
    public void SetDifficultyMedium()
    {
        SetDifficultyAll("medium");
    }

    [ContextMenu("⚙ Set Difficulty (Hard)")]
    public void SetDifficultyHard()
    {
        SetDifficultyAll("hard");
    }
}
