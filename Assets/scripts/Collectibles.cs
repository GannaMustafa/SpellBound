using TMPro;
using UnityEngine;
using System.Collections;


public class Collectibles : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI num;
    private GameObject gameobject;

    private void Start()
    {
        UpdateUI();
        
        
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectable"))
        {
            GameManager.Instance.AddInv();
            gameobject=other.gameObject;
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
