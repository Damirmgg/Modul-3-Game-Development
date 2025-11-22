using UnityEngine;

public class NPCDialog : MonoBehaviour
{
    public GameObject dialogUI;
    private bool playerInRange = false;
    public GameObject wall;
    public MonoBehaviour playerMovement;

    private void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            dialogUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;

            playerMovement.enabled = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Press E to talk");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerInRange = false;
            dialogUI.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f;

            playerMovement.enabled = true;
        }
    }
    public void AcceptAnswer()
    {
        dialogUI.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        playerMovement.enabled = true;

        Debug.Log("NPC: All right, you can go in.");
        wall.SetActive(false);

    }
}
