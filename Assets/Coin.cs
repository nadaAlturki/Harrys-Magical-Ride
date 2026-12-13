using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // التحقق مما إذا كان الكائن الذي اصطدم بالعملة هو اللاعب (الطائر)
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name.Contains("harry"))
        {
            // البحث عن مدير اللعبة أو الـ Logic Manager لإضافة نقطة عملة
            LogicScript logic = Object.FindFirstObjectByType<LogicScript>();
            if (logic != null)
            {
                logic.AddCoin(); // دالة سنقوم بإضافتها في مدير اللعبة لحساب العملات
            }

            // تدمير (إخفاء) العملة فور جمعها
            Destroy(gameObject);
        }
    }
}
