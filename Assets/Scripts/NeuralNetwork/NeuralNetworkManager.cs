
using UnityEngine;
using UnityEngine.InputSystem;

public class NeuralNetworkManager : MonoBehaviour
{

    public PlayerDataCollector dataCollector;

    public bool IsTrained { get; private set; } = false;
    public int hiddenNeurons = 12;
    public int epochs = 200;
    public float learningRate = 0.01f;

    private NeuralNetwork neuralNetwork;

    private void Start()
    {
        // Cria a rede neural
        neuralNetwork = new NeuralNetwork(8, hiddenNeurons, 9);

        Debug.Log("Rede neural criada!");
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;
    }

    public void TrainFromCapture()
    {
    TrainNetwork();
    }

    
private void TrainNetwork()
{
    if (dataCollector.samples.Count == 0)
    {
        Debug.Log("Ainda não existem amostras!");
        return;
    }

    neuralNetwork.Train(
        dataCollector.samples,
        epochs,
        learningRate
    );
      
        IsTrained = true;
      
        Debug.Log("Gato treinou com " + dataCollector.samples.Count + " amostras!");      
}

    private void TestPrediction()
    {
        if (dataCollector == null)
            return;

        float[] inputs = dataCollector.GetLatestInputs();

        if (inputs == null)
        {
            Debug.LogWarning("Nenhum dado disponivel!");
            return;
        }

        float[] probabilities = neuralNetwork.Predict(inputs);

        int bestPrediction = 0;

        for (int i = 1; i < probabilities.Length; i++)
        {
            if (probabilities[i] > probabilities[bestPrediction])
            {
                bestPrediction = i;
            }
        }

        Debug.Log("Previsao da rede: " + GetMovementName(bestPrediction));

        Debug.Log("Confianca: " +
            (probabilities[bestPrediction] * 100f).ToString("F1") + "%");
    }

    private string GetMovementName(int direction)
    {
        switch (direction)
        {
            case 0: return "Parado";
            case 1: return "Cima";
            case 2: return "Baixo";
            case 3: return "Esquerda";
            case 4: return "Direita";
            case 5: return "Diagonal superior esquerda";
            case 6: return "Diagonal superior direita";
            case 7: return "Diagonal inferior esquerda";
            case 8: return "Diagonal inferior direita";

            default: return "Desconhecido";
        }
    }

    public int PredictDirection()
{
    if (dataCollector == null)
        return -1;

    float[] inputs = dataCollector.GetLatestInputs();

    if (inputs == null)
        return -1;

    float[] probabilities = neuralNetwork.Predict(inputs);

    int bestDirection = 0;

    for (int i = 1; i < probabilities.Length; i++)
    {
        if (probabilities[i] > probabilities[bestDirection])
        {
            bestDirection = i;
        }
    }

    return bestDirection;
}
}