using TMPro;
using UnityEngine;

public class Collectibles : MonoBehaviour
{
    public int inventory =0;
    [SerializeField] TextMeshProUGUI num;

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectable"))
        {
            inventory++;
            other.gameObject.SetActive(false);
            UpdateUI();
        }
    }
    public void UpdateUI()
    {
        num.text = inventory + "";
    }

}
