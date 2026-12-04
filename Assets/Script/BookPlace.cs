using UnityEngine;

public class BookPlace : MonoBehaviour
{
    public DoorOpen door;
    bool opened = false;

    private void OnTriggerEnter(Collider other)
    {
        if (opened) return;

        if (other.CompareTag("MagicBook"))
        {
            opened = true;
            door.OpenDoor();
        }
    }
}