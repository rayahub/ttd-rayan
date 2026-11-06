using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BuyMenu : MonoBehaviour
{
    public GameObject Canvas;
    public GameObject[] Turretpropbs;
    public int turretLevel;
    public TextMeshProUGUI buttonText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if(Canvas.activeSelf)
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;            }
            else
            {
                
            }
        }
        
    }
    public void BuyTurret() {

        for (int i = 0; i < Turretpropbs.Length; i++) 
        {

            if (i == turretLevel)
            {
                Turretpropbs[i].SetActive(true);
            }
           

            else
            {
                Turretpropbs[i].SetActive(false);


            }
        }
        



    }
}
