using UnityEngine;

public class ship : MonoBehaviour
{

    [SerializeField] private float speedX;
    [SerializeField] private GameObject explosionPrefab;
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
            game.LoseLife();
            Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        if(Time.timeScale == 0f)
        {
            return;
        }
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        game.AddScore(scoreAmount);
        Destroy(gameObject);
    }

    private GameManager game;
    [SerializeField] private int scoreAmount;
}
