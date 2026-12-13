using UnityEngine;

public class harryScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;

    public AudioClip hitSound;

    public AudioClip gameOverSound; // صوت الخسارة الجديد
    private AudioSource audioSource;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (logic == null || logic.isGameEnded) return;

        // إذا كان الدرع مفعلاً، لا ينقص شيء ولا يشتغل صوت ضرر أو خسارة
        if (logic.isShieldActive) return;

        if (birdIsAlive)
        {
            // تشغيل صوت الضربة فقط عند الاصطدام
            if (hitSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(hitSound);
            }

            // إنقاص الطاقة (وإذا وصلت 0، LogicScript.TakeDamage ينادي gameOver ويشغل صوت الخسارة)
            logic.TakeDamage(5);

            if (logic.currentPower <= 0)
            {
                birdIsAlive = false;

                GameObject bgmObject = GameObject.Find("AudioManager");
                if (bgmObject != null)
                {
                    AudioSource bgmSource = bgmObject.GetComponent<AudioSource>();
                    if (bgmSource != null)
                    {
                        bgmSource.Stop();
                    }
                }
            }
        }
    }
}
