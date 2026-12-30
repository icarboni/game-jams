using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinematicScript2 : MonoBehaviour
{
    public Sprite sprite1;
    public Sprite sprite2;

    private SpriteRenderer spriteRenderer;
    private float timer = 11.5f;
    private bool timerStarted = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found on this GameObject.");
        }
        else
        {
            // Set the initial sprite to sprite1
            spriteRenderer.sprite = sprite1;
        }
    }

    private void Update()
    {
        if (!timerStarted)
        {
            // Start the timer
            Invoke("ChangeSprite", timer);
            timerStarted = true;
        }
    }

    private void ChangeSprite()
    {
        // Change the sprite to sprite2 after the timer elapses
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite2;
        }
    }
}
