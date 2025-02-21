using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    void OnCollisionEnter(Collision other)
    {
        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("This Object is Friendly");
                break;
            case "Finish":
                Debug.Log("Congrats you completed this level");
                break;
            case "Fuel":
                Debug.Log("This Object is Fuel");
                break;
            default:
                Debug.Log("Sorry, You Blew up");
                break;
        }
    }
}
