using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    private Transform playerTransform;
    private LogicScript logic;

    void Start()
    {
        GameObject playerObj = GameObject.Find("harry 1(Clone)");
        if (playerObj == null)
        {
            playerObj = GameObject.Find("harry");
        }
        if (playerObj == null)
        {
            foreach (GameObject go in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go.name.ToLower().Contains("harry"))
                {
                    playerObj = go;
                    break;
                }
            }
        }

        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        GameObject logicObj = GameObject.Find("Logic Manager");
        if (logicObj != null)
        {
            logic = logicObj.GetComponent<LogicScript>();
        }
    }

    void Update()
    {
        if (logic == null || !logic.isMagnetActive || logic.isGameEnded || playerTransform == null)
            return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= logic.magnetRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                playerTransform.position,
                logic.magnetPullSpeed * Time.deltaTime
            );
        }
    }
}
