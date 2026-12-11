using UnityEngine;
using UnityEngine.InputSystem;

public class ProceduralMusic : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip f2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        InputSystem.actions.FindAction("F2").performed += F2;
        audioSource = GetComponent<AudioSource>();
    }

    private void F2(InputAction.CallbackContext obj)
    {
        audioSource.PlayOneShot(f2);
    }
}

