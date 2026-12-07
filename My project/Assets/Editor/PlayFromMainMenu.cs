using UnityEditor;
using UnityEditor.SceneManagement;

// กด Play ใน Editor แล้วให้เริ่มที่หน้าเมนูเสมอ เหมือนตอนเปิดเกมจริง
// (ไม่ว่าตอนนั้นจะเปิดฉากไหนอยู่ก็ตาม)
[InitializeOnLoad]
public static class PlayFromMainMenu
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";

    static PlayFromMainMenu()
    {
        EditorSceneManager.playModeStartScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath);
    }
}
