using UnityEngine;
using System.Collections.Generic;

public class NeuralNetwork
{
    // Quantidade de neurônios
    private int inputSize;
    private int hiddenSize;
    private int outputSize;

    // Pesos e vieses da rede
    private float[,] weightsInputHidden;
    private float[,] weightsHiddenOutput;

    private float[] biasHidden;
    private float[] biasOutput;

    // Construtor: cria a rede neural
    public NeuralNetwork(int inputs, int hidden, int outputs)
    {
        inputSize = inputs;
        hiddenSize = hidden;
        outputSize = outputs;

        weightsInputHidden = new float[inputSize, hiddenSize];
        weightsHiddenOutput = new float[hiddenSize, outputSize];

        biasHidden = new float[hiddenSize];
        biasOutput = new float[outputSize];

        InitializeWeights();
    }

    // Inicializa os pesos com valores aleatórios
    private void InitializeWeights()
    {
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                weightsInputHidden[i, j] = Random.Range(-0.5f, 0.5f);
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                weightsHiddenOutput[i, j] = Random.Range(-0.5f, 0.5f);
            }
        }
    }

    // Calcula a previsão da rede
    public float[] Predict(float[] inputs)
    {
        float[] hidden = new float[hiddenSize];
        float[] output = new float[outputSize];

        // Camada oculta
        for (int i = 0; i < hiddenSize; i++)
        {
            float sum = biasHidden[i];

            for (int j = 0; j < inputSize; j++)
            {
                sum += inputs[j] * weightsInputHidden[j, i];
            }

            hidden[i] = Mathf.Max(0, sum);
        }

        // Camada de saída
        for (int i = 0; i < outputSize; i++)
        {
            float sum = biasOutput[i];

            for (int j = 0; j < hiddenSize; j++)
            {
                sum += hidden[j] * weightsHiddenOutput[j, i];
            }

            output[i] = sum;
        }

        return Softmax(output);
    }

    // Transforma os resultados em probabilidades
    private float[] Softmax(float[] values)
    {
        float max = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > max)
                max = values[i];
        }

        float total = 0;

        for (int i = 0; i < values.Length; i++)
        {
            values[i] = Mathf.Exp(values[i] - max);
            total += values[i];
        }

        for (int i = 0; i < values.Length; i++)
        {
            values[i] /= total;
        }

        return values;
    }

    // Treina a rede utilizando os dados coletados
    public void Train(List<PlayerDataCollector.TrainingSample> samples,
                      int epochs, float learningRate)
    {
        for (int epoch = 0; epoch < epochs; epoch++)
        {
            foreach (var sample in samples)
            {
                TrainOneSample(sample, learningRate);
            }
        }

        Debug.Log("Treinamento concluido!");
    }

    // Treina a rede utilizando uma amostra
    private void TrainOneSample(
        PlayerDataCollector.TrainingSample sample,
        float learningRate)
    {
        float[] inputs = sample.inputs;
        int correctAnswer = sample.targetClass;

        if (inputs == null || inputs.Length != inputSize ||
            correctAnswer < 0 || correctAnswer >= outputSize)
            return;

        float[] hidden = new float[hiddenSize];
        float[] hiddenRaw = new float[hiddenSize];
        float[] output = new float[outputSize];

        // Calcula a camada oculta
        for (int i = 0; i < hiddenSize; i++)
        {
            float sum = biasHidden[i];

            for (int j = 0; j < inputSize; j++)
            {
                sum += inputs[j] * weightsInputHidden[j, i];
            }

            hiddenRaw[i] = sum;
            hidden[i] = Mathf.Max(0, sum);
        }

        // Calcula a camada de saída
        for (int i = 0; i < outputSize; i++)
        {
            float sum = biasOutput[i];

            for (int j = 0; j < hiddenSize; j++)
            {
                sum += hidden[j] * weightsHiddenOutput[j, i];
            }

            output[i] = sum;
        }

        // Converte os resultados em probabilidades
        output = Softmax(output);

        // Calcula o erro da saída
        float[] outputErrors = new float[outputSize];

        for (int i = 0; i < outputSize; i++)
        {
            outputErrors[i] = output[i];
        }

        outputErrors[correctAnswer] -= 1f;

        // Calcula o erro da camada oculta
        float[] hiddenErrors = new float[hiddenSize];

        for (int i = 0; i < hiddenSize; i++)
        {
            float error = 0;

            for (int j = 0; j < outputSize; j++)
            {
                error += outputErrors[j] * weightsHiddenOutput[i, j];
            }

            // ReLU: se o valor original for negativo, o erro é zero
            if (hiddenRaw[i] <= 0)
                error = 0;

            hiddenErrors[i] = error;
        }

        // Ajusta os pesos da camada de saída
        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                weightsHiddenOutput[i, j] -=
                    learningRate * hidden[i] * outputErrors[j];
            }
        }

        // Ajusta os vieses da saída
        for (int i = 0; i < outputSize; i++)
        {
            biasOutput[i] -= learningRate * outputErrors[i];
        }

        // Ajusta os pesos da camada de entrada
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                weightsInputHidden[i, j] -=
                    learningRate * inputs[i] * hiddenErrors[j];
            }
        }

        // Ajusta os vieses da camada oculta
        for (int i = 0; i < hiddenSize; i++)
        {
            biasHidden[i] -= learningRate * hiddenErrors[i];
        }
    }
}