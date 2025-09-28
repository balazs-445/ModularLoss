using UnityEngine;

public class elevatorScript : MonoBehaviour
{
    public Animator elevatorAnimator;
    public gameManager gameManager;
    public bool isActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = gameManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Travel()
    {
        if(!isActive) return;
        gameManager.GetComponent<gameManager>().LoadNextScene();
    }

    public void Activate()
    {
        elevatorAnimator.SetTrigger("open");
        isActive = true;
        Debug.Log("Elevator activated.");
    }
}
