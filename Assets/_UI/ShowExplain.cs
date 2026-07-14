using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShowExplain : MonoBehaviour
{
    [SerializeField]private GameObject[] gameObjects;
    private int currentcount=0;
    private void Awake()
    {
        gameObjects[0].SetActive(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("dddd");
            if(currentcount>0)
            {
                gameObjects[currentcount].SetActive(false);
                currentcount--;
                gameObjects[currentcount].SetActive(true);
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if(currentcount<6)
            {
                gameObjects[currentcount].SetActive(false);
                currentcount++;
                gameObjects[currentcount].SetActive(true);
            }
        }
    }
}
