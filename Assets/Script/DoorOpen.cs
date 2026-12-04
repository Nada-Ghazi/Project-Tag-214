using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    public void OpenDoor()
    {
        transform.Rotate(0, 90, 0);
    }
}