using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class OptionsMenuController : MonoBehaviour
{
    public KeyCode optionsMenuKey = KeyCode.Escape;
    public GameObject optionsMenuCanvas;
    public FirstPersonController firstPersonController;

    private bool isOptionsMenuOpen = false;
    private bool isPlayerFrozen = false;
    private float previousTimeScale;

    private void Start()
    {
        if (optionsMenuCanvas != null)
        {
            optionsMenuCanvas.SetActive(false);
        }

        // Keep the cursor visible in the Main Menu scene
        if (SceneManager.GetActiveScene().name == "Main Menu")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void Update()
    {
        // Toggle the options menu
        if (Input.GetKeyDown(optionsMenuKey))
        {
            if (!isOptionsMenuOpen)
            {
                OpenOptions();
            }
            else
            {
                CloseOptions();
            }
        }
    }

    public void OpenOptions()
    {
        if (isOptionsMenuOpen)
            return;

        isOptionsMenuOpen = true;

        // Store the previous time scale and pause the game
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Unlock and show the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Freeze player movement
        if (firstPersonController != null)
        {
            firstPersonController.enabled = false;
            isPlayerFrozen = true;
        }

        // Show the options menu
        optionsMenuCanvas.SetActive(true);
    }

    public void CloseOptions()
    {
        if (!isOptionsMenuOpen)
            return;

        isOptionsMenuOpen = false;

        // Restore the previous time scale
        Time.timeScale = previousTimeScale;

        // Keep the cursor visible in the Main Menu scene
        if (SceneManager.GetActiveScene().name == "Main Menu")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Lock and hide the cursor in gameplay scenes
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Unfreeze player movement
        if (isPlayerFrozen && firstPersonController != null)
        {
            firstPersonController.enabled = true;
            isPlayerFrozen = false;
        }

        // Hide the options menu
        optionsMenuCanvas.SetActive(false);
    }
}

