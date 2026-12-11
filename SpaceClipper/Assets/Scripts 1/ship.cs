using UnityEngine;

public class ship : MonoBehaviour
{

    [SerializeField] private float speedX;
    float shipWidth;
    [SerializeField] private float resetXPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shipWidth = GetComponent<SpriteRenderer>().bounds.size.x;
        game = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + new Vector3(speedX * Time.deltaTime, 0f, 0f); 
        if(transform.position.x + (shipWidth / 2f) < 0)
        {
            transform.position = new Vector3(resetXPosition, transform.position.y, transform.position.z);
        }
    }

    private void OnMouseDown()
    {
        gameObject.SetActive(false);
        game.AddScore(scoreAmount);
    }

    private GameManager game;
    [SerializeField] private int scoreAmount;
}
