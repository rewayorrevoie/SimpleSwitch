using UnityEngine;

public class SimpleSwitch : MonoBehaviour
{
    public Light myLight;       // перетяни лампочку
    public GameObject myText;    //  перетяни текст "Нажми F"
    private bool inside = false;

    void Start()
    {
        if (myText != null) myText.SetActive(false);
    }

    void Update()
    {
        if (inside && Input.GetKeyDown(KeyCode.F))
        {
            myLight.enabled = !myLight.enabled;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inside = true;
            if (myText != null) myText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inside = false;
            if (myText != null) myText.SetActive(false);
        }
    }
}