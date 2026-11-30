
using UnityEngine;
using TMPro;

public class CatchTheCat : MonoBehaviour
{
    public int lives = 15;
    public TMP_Text LivesText;
    public SceneOnAndOff sceneOnAndOff;
    // Referência à rede neural
    public NeuralNetworkManager neuralManager;

    private Rigidbody2D playerRb;
    private Vector2 playerInitialPosition;

    private void Awake()
    {
        lives = 15;
        // Pega o Rigidbody do jogador
        playerRb = GetComponent<Rigidbody2D>();

        // Guarda a posição inicial do jogador
        playerInitialPosition = playerRb.position;
        LivesText = GameObject.Find("Lives").GetComponent<TMP_Text>();
        sceneOnAndOff = GameObject.Find("GameManager").GetComponent<SceneOnAndOff>();
    }

    private void Start()
    {
        UpdateLivesText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se o jogador encostou no gato
        if (collision.CompareTag("Cat"))
        {
            lives--;

            UpdateLivesText();

            // Treina a rede neural a cada captura
            if (neuralManager != null)
            {
            neuralManager.TrainFromCapture();
            }

            // Retorna o gato à posição inicial
            collision.transform.position = new Vector3(-3.5f, 0, 0);

            // Retorna o jogador à posição inicial
            ResetPositions();

            if (lives <= 0)
            {
                lives = 15;
                LivesText.text = "Vidas Restantes: " + lives;
                sceneOnAndOff.SceneOff();
            }
        }
    }

    private void UpdateLivesText()
    {
        if (LivesText != null)
        {
            LivesText.text = "Vidas Restantes: " + lives;
        }
    }

    private void ResetPositions()
    {
        playerRb.position = playerInitialPosition;
        playerRb.linearVelocity = Vector2.zero;
        playerRb.angularVelocity = 0f;
    }
}