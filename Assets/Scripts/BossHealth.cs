using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public GameObject panel;   // the Panel object
    public Slider slider;      // the Slider inside it

    private EnemyHealth bossHealth;
    private bool tracking = false;

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show(GameObject boss)
    {
        bossHealth = boss.GetComponent<EnemyHealth>();
        if (bossHealth == null) return;

        slider.maxValue = bossHealth.maxHealth;
        slider.value = bossHealth.Health;
        panel.SetActive(true);
        tracking = true;
    }

    void Update()
    {
        if (!tracking) return;

        // The boss was destroyed, so hide the bar
        if (bossHealth == null)
        {
            panel.SetActive(false);
            tracking = false;
            return;
        }

        slider.value = bossHealth.Health;
    }
}