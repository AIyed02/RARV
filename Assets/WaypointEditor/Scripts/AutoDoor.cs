using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private AudioSource _audioSource;
    private bool _isOpen = false;
    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    void Start()
    {
        _closedRotation = transform.rotation;
        _openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
        _audioSource = gameObject.AddComponent<AudioSource>();
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger touché par : " + other.gameObject.name);
        if (!other.CompareTag("Player")) return;
        _isOpen = true;
        if (openSound) _audioSource.PlayOneShot(openSound);
}
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _isOpen = false;
        if (closeSound) _audioSource.PlayOneShot(closeSound);
    }

    void Update()
    {
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            _isOpen ? _openRotation : _closedRotation,
            Time.deltaTime * speed
        );
    }
}
