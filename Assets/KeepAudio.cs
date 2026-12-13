using UnityEngine;

public class KeepAudio : MonoBehaviour
{
    private static KeepAudio instance;

    void Awake()
    {
        // منع تكرار الصوت إذا عدنا للقائمة الرئيسية مرة أخرى
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        // منع حذف هذا الكائن عند الانتقال بين المشاهد
        DontDestroyOnLoad(gameObject);
    }
}
