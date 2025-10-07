using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerData playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("health = " + playerData.health);
        print ("name = " + playerData.name);
        print("lives = " + playerData.lives);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
