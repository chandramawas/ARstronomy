using UnityEngine;

public class PlanetInteraction : MonoBehaviour
{
    public GameObject infoPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    public void TogglePanel()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(!infoPanel.activeSelf);
        }
    }
}