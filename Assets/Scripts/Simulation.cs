using UnityEngine;

public class Simulation : MonoBehaviour
{
    [SerializeField]
    [Range(0, 100)]
    private int _populationSize = 50;

    [SerializeField]
    [Range(1, 50)]
    private uint _maxNumSimulationSteps = 20;

    [SerializeField]
    [Range(1, 50)]
    private int _numPossibleMoves = 10;

    [SerializeField]
    [Range(0, 1)]
    private float _mutationRate = 0.01f;

    [SerializeField]
    [Range(0, 50)]
    private uint _bestIndexThreshold;

    private System.Random _random;
    private GeneticAlgorithm<uint> geneticAlgorithm;

    [SerializeField]
    private string _filePath;

    private void Start()
    {
        _random = new();

        geneticAlgorithm = new GeneticAlgorithm<uint>(_populationSize, (int)_maxNumSimulationSteps, _random, GetRandomGene, FitnessFunction, _bestIndexThreshold, _mutationRate);

        _filePath = Application.persistentDataPath + "/" + "GeneticSave";
    }

    private uint GetRandomGene()
    {
        return (uint)_random.Next(_numPossibleMoves);
    }

    private float FitnessFunction(int index)
    {
        float score = 0.0f;

        for (int i = 0; i < geneticAlgorithm.Population[index].Genes.Length; ++i)
        {

        }

        return score;
    }
}