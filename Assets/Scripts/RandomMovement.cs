
using UnityEngine;

public class RandomMovement : MonoBehaviour
{

    public float speed = 3f;
    public float minChangeTime = 1f;
    public float maxChangeTime = 3f;

    public LayerMask obstacleLayers;
    public float detectionDistance = 1.5f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    public NeuralNetworkManager neuralManager;

    private Rigidbody2D rb;
    private Vector2 movementDirection;

    private float timer;
    private bool intelligentMode = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        ChooseRandomDirection();
    }

    private void Update()
    {
        bool isWalking = movementDirection != Vector2.zero;

        animator.SetBool("IsWalking", isWalking);

     
    if (movementDirection.x < 0)
        {
        spriteRenderer.flipX = true;
        }
        else if (movementDirection.x > 0)
        {
        spriteRenderer.flipX = false;
        }

        if (neuralManager != null &&
            neuralManager.IsTrained &&
            !intelligentMode)
        {
            intelligentMode = true;
            EscapePlayer();
        }

        // Conta o tempo para trocar de direção
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            if (intelligentMode)
                EscapePlayer();
            else
                ChooseRandomDirection();
        }
    }

    private void FixedUpdate()
    {
        // Executa o movimento
        rb.MovePosition(
            rb.position +
            movementDirection * speed * Time.fixedDeltaTime
        );
    }

    // Movimento aleatório
    private void ChooseRandomDirection()
    {
        movementDirection = Random.insideUnitCircle.normalized;

        timer = Random.Range(minChangeTime, maxChangeTime);
    }

    // Movimento inteligente
    private void EscapePlayer()
    {
        movementDirection = GetEscapeDirection();

        timer = Random.Range(minChangeTime, maxChangeTime);

        Debug.Log("Direção de fuga: " + movementDirection);
    }

    // Converte a classe prevista em uma direção
    private Vector2 GetDirection(int prediction)
    {
        switch (prediction)
        {
            case 1: return Vector2.up;
            case 2: return Vector2.down;
            case 3: return Vector2.left;
            case 4: return Vector2.right;
            case 5: return new Vector2(-1, 1).normalized;
            case 6: return new Vector2(1, 1).normalized;
            case 7: return new Vector2(-1, -1).normalized;
            case 8: return new Vector2(1, -1).normalized;

            default: return Vector2.zero;
        }
    }

    // Calcula a direção de fuga
    private Vector2 GetEscapeDirection()
    {
        if (neuralManager == null ||
            neuralManager.dataCollector == null ||
            neuralManager.dataCollector.PlayerTransform == null)
        {
            return Random.insideUnitCircle.normalized;
        }

        // Direção oposta à posição do cachorro
        Vector2 awayFromPlayer =
            (transform.position -
            neuralManager.dataCollector.PlayerTransform.position).normalized;

        // Se os personagens estiverem na mesma posição
        if (awayFromPlayer == Vector2.zero)
        {
            awayFromPlayer = Random.insideUnitCircle.normalized;
        }

        // Previsão da rede neural
        int prediction = neuralManager.PredictDirection();

        Vector2 predictedDirection = GetDirection(prediction);

        // Direção contrária ao movimento previsto
        Vector2 oppositePrediction = -predictedDirection;

        // Combina as duas informações
        Vector2 escapeDirection =
            awayFromPlayer + oppositePrediction * 0.5f;

        // Evita uma direção zerada
        if (escapeDirection.sqrMagnitude < 0.01f)
        {
            escapeDirection = awayFromPlayer;
        }

        return AvoidObstacles(escapeDirection.normalized);
    }

    private Vector2 AvoidObstacles(Vector2 desiredDirection)
{
    // Testa oito direções possíveis
    float[] angles = { 0, 45, -45, 90, -90, 135, -135, 180 };

    Vector2 bestDirection = desiredDirection;
    float bestScore = -1f;
    float bestDistance = -1f;

    foreach (float angle in angles)
    {
        // Gira a direção desejada
        Vector2 direction =
            Quaternion.Euler(0, 0, angle) * desiredDirection;

        // Verifica se existe obstáculo
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            detectionDistance,
            obstacleLayers
        );

        // Calcula a distância livre
        float freeDistance = hit.collider == null
            ? detectionDistance
            : hit.distance;

        // Prioriza caminhos livres próximos da direção desejada
        float directionScore = Vector2.Dot(
            desiredDirection,
            direction
        );

        if (hit.collider == null)
        {
            if (directionScore > bestScore)
            {
                bestScore = directionScore;
                bestDirection = direction;
            }
        }
        else if (bestScore < 0 && freeDistance > bestDistance)
        {
            bestDistance = freeDistance;
            bestDirection = direction;
        }
    }

    return bestDirection.normalized;
}


}
