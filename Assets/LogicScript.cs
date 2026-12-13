using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;

    public GameObject gameOverScreen;

    public GameObject winScreen;     // واجهة الفوز
    public AudioClip winSound;       // ملف صوت الفوز

    public AudioClip hitSound;       // صوت الضربة فقط عند الاصطدام
    public AudioClip gameOverSound;  // صوت الخسارة يشتغل فقط عند الخسارة الفعلية
    private AudioSource audioSource; // مكون تشغيل الصوت
    public bool isGameEnded = false;  // لمنع استمرار احتساب النقاط بعد الانتهاء

    // === متغيرات العملات ===
    public int coinScore = 0;
    public Text coinText;

    // === نصوص النتائج النهائية في WinScreen ===
    public Text finalCoinsText;
    public Text finalPipesText;

    public Text gameOverCoinsText;
    public Text gameOverPipesText;

    // === مؤقت إنهاء اللعبة للتقييم (دقيقة أو أقل) ===
    public float levelDuration = 45f;
    private float remainingTime;

    // === متغيرات نظام الطاقة (100% إلى 0%) ===
    public int maxPower = 100;
    public int currentPower;
    public Slider powerBar;
    public Image powerFillImage;

    // === متغيرات نظام المكافآت: المغناطيس (Magnet) ===
    public int magnetPipesRequired = 10;
    public float magnetDuration = 10f;
    public bool isMagnetActive = false;
    private float magnetTimer = 0f;
    public float magnetRange = 6f;
    public float magnetPullSpeed = 10f;
    public GameObject magnetAura;

    public Text magnetStatusText;

    // === متغيرات نظام المكافآت: الدرع (Shield) ===
    public int shieldCoinsRequired = 10;
    public float shieldDuration = 8f;
    public bool isShieldActive = false;
    private float shieldTimer = 0f;
    public Text shieldStatusText;

    void Start()
    {
        //  إرجاع حركة اللعبة لطبيعتها (لو كانت متوقفة عند الفوز)
        Time.timeScale = 1f;

        remainingTime = levelDuration;

        if (shieldStatusText != null)
        {
            shieldStatusText.gameObject.SetActive(false);
        }

        if (magnetStatusText != null)
        {
            magnetStatusText.gameObject.SetActive(false);
        }
        SetMagnetAuraActive(false);

        currentPower = maxPower;
        if (powerBar != null)
        {
            powerBar.maxValue = maxPower;
            powerBar.value = currentPower;
        }
        if (powerFillImage != null)
        {
            powerFillImage.color = Color.yellow;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        //  إعادة تشغيل موسيقى الخلفية تلقائياً عند ضغط Play Again
        GameObject bgmObject = GameObject.Find("AudioManager");
        if (bgmObject != null)
        {
            AudioSource bgmSource = bgmObject.GetComponent<AudioSource>();
            if (bgmSource != null)
            {
                if (!bgmSource.isPlaying)
                {
                    bgmSource.Play();
                }
            }
        }
    }

    void Update()
    {
        if (isGameEnded) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            gameWin();
        }

        // مؤقت المغناطيس وتأثير النبض البرمجي للهالة
        if (isMagnetActive)
        {
            magnetTimer -= Time.deltaTime;

            SetMagnetAuraActive(true);
            Transform auraTr = GetActiveMagnetAuraTransform();
            if (auraTr != null)
            {
                float pulse = 6f + Mathf.Sin(Time.time * 12f) * 0.15f;
                auraTr.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (magnetTimer <= 0f)
            {
                isMagnetActive = false;

                if (magnetStatusText != null)
                {
                    magnetStatusText.gameObject.SetActive(false);
                }
                magnetTimer = 0f;
                SetMagnetAuraActive(false);
            }
        }

        // مؤقت الدرع
        if (isShieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f)
            {
                isShieldActive = false;
                shieldTimer = 0f;
                if (shieldStatusText != null)
                {
                    shieldStatusText.gameObject.SetActive(false);
                }
            }
        }
    }

    [ContextMenu("Increase Score")]
    public void addScore( int scoreToAdd)
    {
        if (isGameEnded) return; // يوقف التجميع إذا فاز أو خسر اللاعب
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();

        // تفعيل المغناطيس لمدة 10 ثوانٍ عند عبور 10 أنابيب
        if (playerScore >= magnetPipesRequired && playerScore % magnetPipesRequired == 0)
        {
            isMagnetActive = true;
            magnetTimer = magnetDuration;
            if (magnetStatusText != null)
            {
                magnetStatusText.text = "Magnet Activated";
                magnetStatusText.gameObject.SetActive(true);
            }
            SetMagnetAuraActive(true);

        }

        // التثبت من شرط الفوز عند تجاوز أو بلوغ 20 نقطة
        if (playerScore >= 20)
        {
            gameWin();
        }
    }
    public void restartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameOver()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (gameOverSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        if (gameOverCoinsText != null)
        {
            gameOverCoinsText.text = "Coins: " + coinScore;
        }

        if (gameOverPipesText != null)
        {
            gameOverPipesText.text = "Pipes Passed: " + playerScore;
        }

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
    }
    public void gameWin()
    {
        isGameEnded = true;

        // إيقاف اللعبة تماماً
        Time.timeScale = 0f;

        // 1. إيقاف موسيقى الخلفية
        GameObject bgmObject = GameObject.Find("AudioManager");
        if (bgmObject != null)
        {
            AudioSource bgmSource = bgmObject.GetComponent<AudioSource>();
            if (bgmSource != null)
            {
                bgmSource.Stop();
            }
            
        }

        // 2. تشغيل صوت الفوز
        if (winSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(winSound);
        }

        if (finalCoinsText != null)
        {
            finalCoinsText.text = "Coins: " + coinScore;
        }

        if (finalPipesText != null)
        {
            finalPipesText.text = "Pipes Passed: " + playerScore;
        }
        // 3. إظهار واجهة الفوز
        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }
    }
    // === دالة إضافة العملات ===
    public void AddCoin()
    {
        if (isGameEnded) return;

        coinScore++;

        if (coinText != null)
        {
            coinText.text = coinScore.ToString();
        }

        // تفعيل الدرع عند جمع 10 عملات
        if (coinScore >= shieldCoinsRequired && coinScore % shieldCoinsRequired == 0)
        {
            isShieldActive = true;
            shieldTimer = shieldDuration;

            if (shieldStatusText != null)
            {
                shieldStatusText.text = "Shield Activated";
                shieldStatusText.gameObject.SetActive(true);
            }
        }

        Debug.Log("Coins Collected: " + coinScore);
    }

    // === دالة إنقاص الطاقة عند الصدمة ===
    public void TakeDamage(int damageAmount)
    {
        if (isGameEnded) return;
        if (isShieldActive) return; // الدرع يمنع الضرر وقت تفعيله

        currentPower -= damageAmount;
        if (currentPower < 0)
        {
            currentPower = 0;
        }

        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        if (powerBar != null)
        {
            powerBar.value = currentPower;
        }

        if (powerFillImage != null)
        {
            float ratio = (float)currentPower / maxPower;
            powerFillImage.color = Color.Lerp(Color.red, Color.yellow, ratio);
        }

        if (currentPower <= 0)
        {
            gameOver();
        }
    }

    private Transform GetActiveMagnetAuraTransform()
    {
        if (magnetAura != null && magnetAura.scene.IsValid())
        {
            return magnetAura.transform;
        }

        foreach (GameObject go in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.name.ToLower().Contains("harry"))
            {
                Transform found = go.transform.Find("MagnetAura");
                if (found != null) return found;
            }
        }

        foreach (Transform tr in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (tr.name == "MagnetAura") return tr;
        }

        return null;
    }

    private void SetMagnetAuraActive(bool state)
    {
        if (magnetAura != null && magnetAura.scene.IsValid())
        {
            magnetAura.SetActive(state);
        }

        Transform auraTr = GetActiveMagnetAuraTransform();
        if (auraTr != null)
        {
            auraTr.gameObject.SetActive(state);
        }
    }

}
