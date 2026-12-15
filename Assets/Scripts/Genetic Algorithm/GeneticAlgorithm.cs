using System;
using System.Collections.Generic;

public class GeneticAlgorithm<T>
{
    public List<DNA<T>> Population { get; protected set; }
    public uint Generation { get; protected set; }
    public float MutationRate;
    public uint BestIndexThreshold;

    public float BestFitness { get; protected set; }
    public T[] BestGenes { get; protected set; }

    protected Random _random;
    protected float _fitness;
    protected int _dnaSize;
    protected List<DNA<T>> _newPopulation;
    protected Func<T> _randomGene;
    protected Func<int, float> _fitnessFunction;

    public GeneticAlgorithm(int populationSize, int dnaSize, Random random, Func<T> randomGene, Func<int, float> fitnessFunction, uint bestIndexThreshold, float mutationRate = 0.01f)
    {
        Generation = 1;
        MutationRate = mutationRate;
        Population = new List<DNA<T>>(populationSize);
        _newPopulation = new List<DNA<T>>(populationSize);
        _dnaSize = dnaSize;
        _random = random;
        _randomGene = randomGene;
        _fitnessFunction = fitnessFunction;
        BestIndexThreshold = bestIndexThreshold;
        BestGenes = new T[dnaSize];

        for (int i = 0; i < populationSize; ++i)
        {
            Population.Add(new(dnaSize, _random, randomGene, fitnessFunction));
        }
    }

    public void CreateNewGeneration()
    {
        if (Population.Count == 0)
        {
            return;
        }

        CalculateFitness();

        Population.Sort(CompareDNA);

        _newPopulation.Clear();

        for (int i = 0; i < Population.Count; ++i)
        {
            if (i <= BestIndexThreshold)
            {
                _newPopulation.Add(Population[i]);
            }
            else
            {
                DNA<T> parentA = SelectParent();
                DNA<T> parentB = SelectParent();

                DNA<T> child = parentA.Crossover(parentB);

                child.Mutate(MutationRate);

                _newPopulation.Add(child);
            }
        }

        (_newPopulation, Population) = (Population, _newPopulation);
        ++Generation;
    }

    protected int CompareDNA(DNA<T> lhs, DNA<T> rhs)
    {
        if (lhs.Fitness > rhs.Fitness)
        {
            return -1;
        }
        else if (lhs.Fitness < rhs.Fitness)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    protected void CalculateFitness()
    {
        _fitness = 0;
        DNA<T> best = Population[0];

        for (int i = 0; i < Population.Count; ++i)
        {
            _fitness += Population[i].CalculateFitness(i);

            if (Population[i].Fitness > best.Fitness)
            {
                best = Population[i];
            }
        }

        BestFitness = best.Fitness;
        best.Genes.CopyTo(BestGenes, 0);
    }

    protected DNA<T> SelectParent()
    {
        double threshold = _random.NextDouble() * _fitness;

        for (int i = 0; i < Population.Count; ++i)
        {
            if (threshold < Population[i].Fitness)
            {
                return Population[i];
            }

            threshold -= Population[i].Fitness;
        }

        int randomIndex = _random.Next(0, Population.Count);

        return Population[randomIndex];
    }

    #region File I/O
    public void SaveGeneration(string filePath)
    {
        GeneticAlgorithmSaveData<T> saveData = new()
        {
            Generation = Generation,
            PopulationGenes = new(Population.Count)
        };

        for (int i = 0; i < Population.Count; ++i)
        {
            saveData.PopulationGenes.Add(new T[_dnaSize]);
            Array.Copy(Population[i].Genes, saveData.PopulationGenes[i], _dnaSize);
        }

        OutputFile.WriteToBinaryFile(filePath, saveData);
    }

    public bool LoadGeneration(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
        {
            return false;
        }

        var loadData = OutputFile.ReadFromBinaryFile<GeneticAlgorithmSaveData<T>>(filePath);
        Generation = loadData.Generation;
        for (int i = 0; i < loadData.PopulationGenes.Count; ++i)
        {
            if (i >= Population.Count)
            {
                Population.Add(new DNA<T>(_dnaSize, _random, _randomGene, _fitnessFunction, false));
            }
            Array.Copy(loadData.PopulationGenes[i], Population[i].Genes, _dnaSize);
        }

        return true;
    }
    #endregion
}