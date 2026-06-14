using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorSceneSwap : MonoBehaviour
{
    public bool inside = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void OnOpenDoor()
    {
        if (inside)
        {
            inside = false;
            SceneManager.LoadScene("Exterior");
        }
        else
        {
            inside = true;
            SceneManager.LoadScene("Interior");
        }
    }
}
