using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public static gameManager Instance { get; private set; }

    public bool canDoubleJump;
    public bool canDash;
    public bool canGravityFlip;
    public bool canShrink;
    public bool canWallJump;
    public GameObject Canvas;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;
    public GameObject button4;
    public GameObject button5;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Awake()
    {
        // Singleton pattern: biztosítja, hogy csak egy gameManager létezzen
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(Canvas);
        DontDestroyOnLoad(button1);
        DontDestroyOnLoad(button2);
        DontDestroyOnLoad(button3);
        DontDestroyOnLoad(button4);
        DontDestroyOnLoad(button5);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            Debug.Log("Scene loaded. Found PlayerControler, synchronizing abilities.");
            SynchronyzePlayerAbilities(player);
        }
        else
        {
            Debug.LogWarning("Scene loaded, but PlayerControler not found in the new scene.");
        }

        // If loaded scene is main menu (assume index 0 or by name)
        if (scene.name == "MainMenu" || scene.buildIndex == 0)
        {
            Init();
        }
    }

    public void Init()
    {
        canDoubleJump = true;
        canDash = true;
        canGravityFlip = true;
        canShrink = true;
        canWallJump = true;
        Canvas.SetActive(false);
        button1.SetActive(true);
        button2.SetActive(true);
        button3.SetActive(true);
        button4.SetActive(true);
        button5.SetActive(true);
    }

    public void SynchronyzePlayerAbilities(PlayerControler player)
    {
        if (player != null)
        {
            player.SetAbilities(canDoubleJump, canDash, canGravityFlip, canShrink, canWallJump);
        }
        else
        {
            Debug.LogWarning("PlayerControler reference is null. Cannot synchronize abilities.");
        }
    }

    public void StartGame()
    {
        Debug.Log("Button was pressed!");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Ellenőrzi, hogy van-e következő jelenet a Build Settings-ben
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // Ha nincs több jelenet, visszatölti az elsőt (főmenü)
            SceneManager.LoadScene(0);
            Debug.Log("Last scene reached. Loading first scene (index 0).");
        }
    }

    public void LoadSpecificScene(int sceneIndex)
    {
        if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(sceneIndex);
        }
        else
        {
            Debug.LogError("Invalid scene index: " + sceneIndex);
        }
    }

    public void RemoveAbility()
    {
        Canvas.SetActive(true);
        if (canWallJump)
        {
            canWallJump = false;
            button3.SetActive(false);
        }
        else if (canShrink)
        {
            canShrink = false;
            button5.SetActive(false);
        }
        else if (canGravityFlip)
        {
            canGravityFlip = false;
            button4.SetActive(false);
        }
        else if (canDash)
        {
            canDash = false;
            button2.SetActive(false);
        }
        else if (canDoubleJump)
        {
            canDoubleJump = false;
            button1.SetActive(false);
        }
        else
        {
            Debug.Log("No abilities left to remove.");
            return;
        }
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }

    public void DisableDoubleJump()
    {
        canDoubleJump = false;
        button1.SetActive(false);
        Canvas.SetActive(false);
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }

    public void DisableDash()
    {
        canDash = false;
        button2.SetActive(false);
        Canvas.SetActive(false);
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }

    public void DisableGravityFlip()
    {
        canGravityFlip = false;
        button4.SetActive(false);
        Canvas.SetActive(false);
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }

    public void DisableShrink()
    {
        canShrink = false;
        button5.SetActive(false);
        Canvas.SetActive(false);
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }

    public void DisableWallJump()
    {
        canWallJump = false;
        button3.SetActive(false);
        Canvas.SetActive(false);
        // Frissíti a játékos képességeit a jelenetben
        PlayerControler player = FindObjectOfType<PlayerControler>();
        if (player != null)
        {
            SynchronyzePlayerAbilities(player);
        }
    }
}
