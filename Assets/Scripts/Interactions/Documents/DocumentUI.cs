using UnityEngine;
using TMPro;

public class DocumentUI : MonoBehaviour
{
    public static DocumentUI Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject documentPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        Instance = this;
        IsOpen = false;
        documentPanel.SetActive(false);
    }

    public void Open(string title, string body)
    {
        if (IsOpen) { return; }

        titleText.text = title;
        bodyText.text = body;

        IsOpen = true;
        documentPanel.SetActive(true);
    }

    public void Close()
    {
        if (!IsOpen) { return; }

        IsOpen = false;
        documentPanel.SetActive(false);
    }
}