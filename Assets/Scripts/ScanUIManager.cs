using UnityEngine;

public class ScanUIManager : MonoBehaviour
{
    public GameObject statusText;

    private int cardsDetected = 0;

    void Start()
    {
        if (statusText != null) statusText.SetActive(true);
    }

    public void cardFound()
    {
        cardsDetected++;
        UpdateText();
    }

    public void cardLost()
    {
        cardsDetected--;

        if (cardsDetected < 0) cardsDetected = 0;

        UpdateText();
    }

    void UpdateText()
    {
        if (statusText != null)
        {
            statusText.SetActive(cardsDetected == 0);
        }
    }
}