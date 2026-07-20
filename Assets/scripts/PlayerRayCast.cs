using TMPro;
using UnityEngine;
using System.Collections;

public class PlayerRayCast : MonoBehaviour
{
    public float Distance = 100f;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private Animator animator;
    [SerializeField] private TextMeshProUGUI score;

    private bool isGathering = false;

    private void Start()
    {
        UpdateUI();
    }


    void Update()
    {
        if (score != null && GameManager.Instance != null)
        {
            score.text = GameManager.Instance.inventory.ToString();
        }
        if (interactText != null)
        {
            if (!isGathering)
            {
                interactText.text = "";
            }
        }

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Distance))
        {
            if (hit.collider.CompareTag("Collectable") && !isGathering)
            {
                interactText.text = "Press E to collect";

                if (Input.GetKeyDown(KeyCode.E))
                {
                    isGathering = true;
                    animator.SetTrigger("Gather");
                    AudioManager.instance.PlayGatherSound();
                    interactText.text = "";

                    hit.collider.enabled = false;

                    GameManager.Instance.AddInv(8);

                    UpdateUI();

                    StartCoroutine(DestroyGO(hit.collider.gameObject));
                }
            }
        }
    }

    IEnumerator DestroyGO(GameObject objToDisable)
    {
        yield return new WaitForSeconds(3f);

        if (objToDisable != null)
        {
            objToDisable.SetActive(false);
        }

        isGathering = false;
    }
    public void UpdateUI()
    {
        if (score == null)
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            return;
        }

        score.text = GameManager.Instance.inventory.ToString();
    }
}