using TMPro;
using UnityEngine;
using System.Collections;


public class PlayerRayCast : MonoBehaviour
{

    public float Distance=100f;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] Animator animator;
    public Collectibles collectable;


    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        RaycastHit hit;
        if(Physics.Raycast(ray,out hit,Distance))
        {
            if (hit.collider.CompareTag("Collectable"))
            {
                interactText.text = "Press E to collect";
                if (Input.GetKeyDown(KeyCode.E))
                {
                    animator.SetTrigger("Gather");
                    interactText.text = "";
                    StartCoroutine(DestroyGO());
                    GameManager.Instance.inventory++;
                    collectable.UpdateUI();
                }

            }
            else
            {
                    interactText.text = "";
            }
        }
        IEnumerator DestroyGO()
        {
        yield return new WaitForSeconds(3f);
        hit.collider.gameObject.SetActive(false);

        }
    }
    
}
