using UnityEngine;

public class ScreenBounds : MonoBehaviour
{
    private BoxCollider2D topWall, bottomWall, leftWall, rightWall;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        // Create 4 child objects to hold the colliders
        topWall = CreateWall("TopWall");
        bottomWall = CreateWall("BottomWall");
        leftWall = CreateWall("LeftWall");
        rightWall = CreateWall("RightWall");

        UpdateWallPositions();
    }

    BoxCollider2D CreateWall(string name)
    {
        GameObject wall = new GameObject(name);
        wall.transform.parent = transform; // Make it a child of the camera
        wall.tag = "Wall"; // Tag it so bullets can hit it
        
        // Ensure it's on a layer that collides with Player and Enemy
        wall.layer = LayerMask.NameToLayer("Default"); 

        return wall.AddComponent<BoxCollider2D>();
    }

    void UpdateWallPositions()
    {
        // Calculate screen dimensions in world units
        float screenHeight = 2f * cam.orthographicSize;
        float screenWidth = screenHeight * cam.aspect;
        float thickness = 1f; // How thick the invisible wall is

        // Position and size the walls
        topWall.size = new Vector2(screenWidth, thickness);
        topWall.offset = new Vector2(0, screenHeight / 2 + thickness / 2);

        bottomWall.size = new Vector2(screenWidth, thickness);
        bottomWall.offset = new Vector2(0, -screenHeight / 2 - thickness / 2);

        leftWall.size = new Vector2(thickness, screenHeight);
        leftWall.offset = new Vector2(-screenWidth / 2 - thickness / 2, 0);

        rightWall.size = new Vector2(thickness, screenHeight);
        rightWall.offset = new Vector2(screenWidth / 2 + thickness / 2, 0);
    }
}