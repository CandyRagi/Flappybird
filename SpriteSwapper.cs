using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SpriteSwapper : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite frame0; // Drag your first sprite here
    public Sprite frame1; // Drag your second sprite here

    private bool isSwapping = false;

    void Start()
    {
        // Start the swapping coroutine once
        StartCoroutine(SwapSequence());
    }

    IEnumerator SwapSequence()
    {
        while (true)
        {
            // Change to Frame 1
            spriteRenderer.sprite = frame1;

            // Wait for 1 second
            yield return new WaitForSeconds(0.5f);

            // Change back to Frame 0
            spriteRenderer.sprite = frame0;

            // Wait for 1 second before swapping again
            yield return new WaitForSeconds(0.5f);
        }
    }
}