using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5;
    public float deadZone = -22;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (MainMenu.selectedLevel == 1)      // Easy
            moveSpeed = 3f;  // سرعة بطيئة للحركة
        else if (MainMenu.selectedLevel == 2) // Hard
            moveSpeed = 6f;  
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Debug.Log("deleted");
            Destroy(gameObject);
        }
    }
}
