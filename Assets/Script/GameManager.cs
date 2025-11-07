using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject fallingBlockPrefab;

    [Header("UI")]
    public Text timerText;
    public GameObject gameOverUI;

    [Header("Settings")]
    public Vector2Int playerStartPos = new Vector2Int(5, 2);
    public float initialSpawnInterval = 1.5f;

    private GameObject currentPlayer;
    private float survivalTime = 0f;
    private float spawnInterval;
    private float spawnTimer = 0f;
    private bool isGameOver = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        spawnInterval = initialSpawnInterval;
        StartGame();
    }

    void Update()
    {
        if (isGameOver) return;

        survivalTime += Time.deltaTime;
        if (timerText != null)
            timerText.text = "Time: " + survivalTime.ToString("F1");

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnBlock();
            spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.05f); // 徐々に速く
        }
    }

    // --- ゲーム開始／初期化 ---
    void StartGame()
    {
        // UI を隠す
        if (gameOverUI != null) gameOverUI.SetActive(false);

        // 初期設定
        spawnInterval = initialSpawnInterval;
        survivalTime = 0f;
        spawnTimer = 0f;
        isGameOver = false;
        Time.timeScale = 1f;

        // 既存のプレイヤーが残っていたら削除（安全）
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }

        // シーン内に残っている "Player" タグのオブジェクトがあれば全部削除（念のため）
        foreach (var p in GameObject.FindGameObjectsWithTag("Player"))
            Destroy(p);

        // 落ち物も一掃（念のため）
        DestroyAllBlocksSafely();

        // プレイヤー生成
        Vector3 spawnPos = new Vector3(-4.5f + playerStartPos.x, -4.5f + playerStartPos.y, 0f);
        currentPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        currentPlayer.tag = "Player";

        // プレイヤー初期化（PlayerSnake に Init があれば呼ぶ）
        var ps = currentPlayer.GetComponent<PlayerSnake>();
        if (ps != null)
        {
            ps.Init(playerStartPos);
        }
    }

    // --- ブロック生成 ---
    void SpawnBlock()
    {
        float x = Random.Range(-4.5f, 4.5f);
        Vector3 pos = new Vector3(x, 6f, 0f);
        GameObject block = Instantiate(fallingBlockPrefab, pos, Quaternion.identity);
        // ブロックにタグを付けておくと後でまとめて消せる
        block.tag = "Block";
    }

    // --- ゲームオーバー呼び出し ---
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // UI表示
        if (gameOverUI != null) gameOverUI.SetActive(true);

        // 一旦時間を止める（見た目上停止）
        Time.timeScale = 0f;

        // 3秒後にリスタート処理（リアルタイムで待つ）
        StartCoroutine(RestartAfterDelayRealtime(3f));
    }

    IEnumerator RestartAfterDelayRealtime(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        // 落ちているブロックを削除（タグ未定義でも安全に処理）
        DestroyAllBlocksSafely();

        // 既存プレイヤーがあれば破壊（GameOver時に残っている可能性対策）
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }

        // ゲームを再開（再生成）
        StartGame();
    }

    // --- ブロックを安全に全部削除するユーティリティ ---
    void DestroyAllBlocksSafely()
    {
        // タグ "Block" が存在するかを反映的に調べる方法はないため
        // Try/Catch ではなく GameObject.FindGameObjectsWithTag を使うが、タグが無いと例外になる。
        // なのでまずタグが定義されているか確認するヘルパーを使う。
        if (IsTagDefined("Block"))
        {
            var blocks = GameObject.FindGameObjectsWithTag("Block");
            foreach (var b in blocks) Destroy(b);
        }
        else
        {
            // タグが無ければ、落ち物プレハブを生成時に付与したタグが無い想定なので
            // 代替としてシーン内の FallingBlock コンポーネントを持つオブジェクトを消す
            var allBlocks = FindObjectsOfType<FallingBlock>();
            foreach (var fb in allBlocks)
            {
                Destroy(fb.gameObject);
            }
        }
    }

    // --- タグがProjectに登録されているかのチェック ---
    bool IsTagDefined(string tag)
    {
        try
        {
            // Unity の API ではタグリストを直接取得する簡便な公開メソッドが無いため
            // GameObject.FindGameObjectsWithTag を試して例外を捕まえる方法があるが
            // ここでは例外を防ぐため、GameObject.FindWithTag を用いて try/catch で安全に扱う
            GameObject temp = GameObject.FindWithTag(tag);
            // FindWithTag は見つからなくても例外は投げない（見つからないと null を返す）
            // ただし、存在しないタグ名を渡すと UnityException を投げるので try/catch 必須
            return true;
        }
        catch (UnityException)
        {
            return false;
        }
    }
}
