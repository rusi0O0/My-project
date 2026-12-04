using UnityEngine;
using UnityEngine.UI;

public class ATBBarUI : MonoBehaviour
{
    public Image fillImage;

    public void UpdateBar(float currentATB, float atbMax)
    {
        if (fillImage == null || atbMax <= 0)
        {
            return;
        }

        fillImage.fillAmount = Mathf.Clamp01(currentATB / atbMax);
    }
}