using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{
    #region Variables
    public Camera cam;
    public Slider fovSlider;
    public Slider sensitivitySlider;
    public GameObject txtFOV;
    public GameObject txtSensitivity;
    public bool paused;
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        paused = false;

        //fov slider
        fovSlider.gameObject.SetActive(false);
        txtFOV.gameObject.SetActive(false);
        cam.fieldOfView = fovSlider.value;

        //sensitivity slider
        sensitivitySlider.gameObject.SetActive(false);
        txtSensitivity.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (!paused)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }
        //fov
        cam.fieldOfView = fovSlider.value;
    }

    private void Pause()
    {
        Time.timeScale = 0;
        paused = true;

        //Pause Menu
        Cursor.lockState = CursorLockMode.None;

        //fov
        fovSlider.gameObject.SetActive(true);
        txtFOV.gameObject.SetActive(true);

        //sens
        sensitivitySlider.gameObject.SetActive(true);
        txtSensitivity.gameObject.SetActive(true);
    }

    private void Resume()
    {
        Time.timeScale = 1;
        paused = false;

        //Pause Menu
        Cursor.lockState = CursorLockMode.Locked;

        //fov
        fovSlider.gameObject.SetActive(false);
        txtFOV.gameObject.SetActive(false);

        //sens
        sensitivitySlider.gameObject.SetActive(false);
        txtSensitivity.gameObject.SetActive(false);
    }

    public void EndGame()
    {
        Cursor.lockState = CursorLockMode.None;
        print("Game Over");

        Sound s = Array.Find(FindObjectOfType<AudioManager>().sounds, sound => sound.name == "Theme");
        s.source.Stop();
        FindObjectOfType<AudioManager>().Play("GameOver");

        //activate menu
        SceneManager.LoadScene(2);
    }
}
