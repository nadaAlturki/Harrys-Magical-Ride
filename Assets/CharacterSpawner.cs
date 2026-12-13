using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    // مصفوفة نضع فيها الـ Prefabs الخاصة بالشخصيات الأربع بترتيبها في المتجر
    public GameObject[] characterPrefabs;

    // نقطة البداية (Spawn Point) التي ستظهر فيها الشخصية داخل مشهد اللعب
    public Transform spawnPoint;

    void Start()
    {
        // قراءة رقم الشخصية المختارة من الذاكرة، وإذا لم يوجد شيء نضع 0 كقيمة افتراضية (هاري)
        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

        // التحقق من أن المصفوفة تحتوي على شخصيات وأن الرقم ضمن النطاق الصحيح
        if (characterPrefabs != null && characterPrefabs.Length > selectedIndex)
        {
            GameObject characterToSpawn = characterPrefabs[selectedIndex];

            if (characterToSpawn != null)
            {
                // إنشاء الشخصية في المشهد عند النقطة المحددة
                Instantiate(characterToSpawn, spawnPoint.position, Quaternion.identity);
                Debug.Log("Spawned Character Index: " + selectedIndex);
            }
        }
        else
        {
            Debug.LogWarning("Selected character index is out of range or Prefab array is empty!");
        }
    }
}
