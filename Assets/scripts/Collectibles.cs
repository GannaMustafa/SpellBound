using TMPro;
using UnityEngine;
using System.Collections;


public class Collectibles : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI num;

    private void Start()
    {
        UpdateUI();
        
        
    }

    IEnumerator Collect()
    {
        yield return new WaitForSeconds(5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectable"))
        {
            GameManager.Instance.AddInv();
            other.gameObject.SetActive(false);
            UpdateUI();
        }
    }
    public void UpdateUI()
    {
        if (num != null)
        {
            num.text = GameManager.Instance.inventory.ToString();
        }
    }

}
