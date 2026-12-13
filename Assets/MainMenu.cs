using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // تم التعديل ليدعم Text (Legacy)

public class MainMenu : MonoBehaviour
{
    public static int selectedLevel = 1;

    // تم تغيير نوع المتغير إلى Text العادي
    public Text levelButtonText;

    void Start()
    {
        UpdateLevelText();
    }

    public void ToggleLevel()
    {
        if (selectedLevel == 1)
        {
            selectedLevel = 2;
        }
        else
        {
            selectedLevel = 1;
        }
        UpdateLevelText();
    }

    void UpdateLevelText()
    {
        if (levelButtonText != null)
        {
            if (selectedLevel == 1)
                levelButtonText.text = "Level: Easy";
            else
                levelButtonText.text = "Level: Hard";
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    // متغير نافذة المتجر لإغلاقها بعد اختيار الشخصية
    public GameObject shopPanel;

    // دالة اختيار وحفظ الشخصية من المتجر
    public void SelectCharacter(int characterIndex)
    {
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save();

        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }
    // دالة لفتح نافذة المتجر عند الضغط على زر Shop
    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }
    }
}