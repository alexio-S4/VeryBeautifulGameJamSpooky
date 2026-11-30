using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class TextReader : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    private string[] lines;
    public float textSpeed;
    private int index;
    [HideInInspector] public bool isTalking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame || Input.anyKeyDown)
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    public void DisplayText(string[] newLines)
    {
        SoundManager.instance.playRandomDialogue(); // Trop tard, voir où le mettre ?

        lines = newLines;
        gameObject.SetActive(true);
        isTalking = true;
        index = 0;
        textComponent.text = string.Empty;
        StartCoroutine(TypeLine());

    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {

        if (index < lines.Length - 1)
        {
            index ++;
            textComponent.text = string.Empty;
            StartCoroutine (TypeLine());
        }
        else
        {
            isTalking = false;
            gameObject.SetActive(false);
        }
    }
}
