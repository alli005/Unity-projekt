using System.Buffers.Text;
using System.Security.Cryptography;
using UnityEngine;

public class ButtonAction: MonoBehaviour
{
    [SerializeField]
    GameObject ui;
    public void PlayButtonPressed()
    {
        ui.SetActive(false);
    }
    public void BringMenu()
    {
        ui.SetActive(true);
    }
}
