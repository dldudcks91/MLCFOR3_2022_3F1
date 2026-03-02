#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class StageDebugWindow : EditorWindow
{
    const string PREFS_KEY = "DebugStartStage";

    [MenuItem("Tools/Stage Debug")]
    static void Open()
    {
        GetWindow<StageDebugWindow>("Stage Debug").Show();
    }

    void OnGUI()
    {
        int saved = EditorPrefs.GetInt(PREFS_KEY, -1);

        GUILayout.Space(10);
        GUILayout.Label("디버그 시작 스테이지", EditorStyles.boldLabel);
        GUILayout.Space(5);

        bool isActive = saved > 0;
        bool toggle = EditorGUILayout.Toggle("강제 스테이지 활성화", isActive);

        if (toggle)
        {
            int current = isActive ? saved : 1;
            int next = EditorGUILayout.IntSlider("스테이지 (1~100)", current, 1, 100);
            EditorPrefs.SetInt(PREFS_KEY, next);

            GUILayout.Space(5);
            EditorGUILayout.HelpBox("인게임 진입 시 스테이지 " + next + " 으로 강제 시작됩니다.", MessageType.Info);
        }
        else
        {
            EditorPrefs.SetInt(PREFS_KEY, -1);
            GUILayout.Space(5);
            EditorGUILayout.HelpBox("비활성화 — 정상 동작합니다.", MessageType.None);
        }
    }
}
#endif
