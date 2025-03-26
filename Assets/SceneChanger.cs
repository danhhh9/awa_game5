using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // استيراد مكتبة الـ UI

public class SceneChanger : MonoBehaviour
{
    public string DockThing; // اسم المشهد الذي سيتم تحميله

    private void Start()
    {
        // الحصول على الزر تلقائيًا وإضافة الوظيفة له عند الضغط
        GetComponent<Button>().onClick.AddListener(ChangeScene);
    }

    void ChangeScene()
    {
        SceneManager.LoadScene(DockThing);
    }
}
