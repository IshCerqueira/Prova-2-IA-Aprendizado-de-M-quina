
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataCollector : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Transform cat;

    [SerializeField] private float sampleInterval = 0.25f;

    [SerializeField] private float arenaHalfWidth = 8f;
    [SerializeField] private float arenaHalfHeight = 5f;

    public Transform PlayerTransform { get { return player.transform; } }  

    // Stores all collected training examples
    [System.Serializable]
    public class TrainingSample
    {
        public float[] inputs;
        public int targetClass;

        public TrainingSample(float[] inputs, int targetClass)
        {
            this.inputs = inputs;
            this.targetClass = targetClass;
        }
    }

    public List<TrainingSample> samples = new List<TrainingSample>();

    private float timer;

    private Vector2 previousDirection;
    private float[] pendingInputs;

    private bool hasPendingSample = false;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= sampleInterval)
        {
            timer = 0f;
            CollectSample();
        }
    }

    private void CollectSample()
    {
        if (player == null || cat == null)
            return;

        Vector2 currentDirection = player.CurrentDirection;

        // Complete the previous sample using
        // the movement observed in this interval.
        if (hasPendingSample)
        {
            int target = ClassifyDirection(currentDirection);

            samples.Add(
                new TrainingSample(pendingInputs, target)
            );

            if (samples.Count % 20 == 0)
            {
                Debug.Log("Training samples collected: " + samples.Count);
            }
        }

        // Collect current player information
        float maxSpeed = Mathf.Max(player.MaxSpeed, 0.001f);

        Vector2 velocity = player.CurrentVelocity / maxSpeed;

        // Relative position from dog to cat
        Vector2 relativePosition =
            (Vector2)cat.position - (Vector2)player.transform.position;

        float relativeX = Mathf.Clamp(
            relativePosition.x / arenaHalfWidth, -1f, 1f
        );

        float relativeY = Mathf.Clamp(
            relativePosition.y / arenaHalfHeight, -1f, 1f
        );

        // Create the neural network input
        pendingInputs = new float[]
        {
            velocity.x,
            velocity.y,

            currentDirection.x,
            currentDirection.y,

            previousDirection.x,
            previousDirection.y,

            relativeX,
            relativeY
        };

        previousDirection = currentDirection;

        hasPendingSample = true;
        Debug.Log("Total de amostras: " + samples.Count);
    }

    private int ClassifyDirection(Vector2 direction)
    {
        if (direction.magnitude < 0.1f)
            return 0;

        bool right = direction.x > 0.1f;
        bool left = direction.x < -0.1f;
        bool up = direction.y > 0.1f;
        bool down = direction.y < -0.1f;

        if (up && left) return 5;
        if (up && right) return 6;
        if (down && left) return 7;
        if (down && right) return 8;

        if (up) return 1;
        if (down) return 2;
        if (left) return 3;
        if (right) return 4;

        return 0;
    }

    public float[] GetLatestInputs()
{
    if (pendingInputs == null)
        return null;

    return (float[])pendingInputs.Clone();
}
}