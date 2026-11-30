using System;

public class DNA<T>
{
    public T[] Genes { get; protected set; }
    public float Fitness { get; protected set; }

    protected Random _random;

    protected Func<T> _randomGene;
    protected Func<int, float> _calculateFitness;

    public DNA(int size, Random random, Func<T> randomGeneFunction, Func<int, float> calculateFitness, bool initGenes = true)
    {
        Genes = new T[size];
        Fitness = 0.0f;
        _random = random;
        _randomGene = randomGeneFunction;
        _calculateFitness = calculateFitness;

        if (initGenes)
        {
            for (int i = 0; i < size; ++i)
            {
                Genes[i] = randomGeneFunction();
            }
        }
    }

    public float CalculateFitness(int index)
    {
        Fitness = _calculateFitness(index);
        return Fitness;
    }

    public DNA<T> Crossover(DNA<T> other)
    {
        DNA<T> child = new(Genes.Length, _random, _randomGene, _calculateFitness, false);

        for (int i = 0; i < Genes.Length; ++i)
        {
            child.Genes[i] = _random.NextDouble() < 0.5 ? Genes[i] : other.Genes[i];
        }

        return child;
    }

    public void Mutate(float mutationRate)
    {
        for (int i = 0; i < Genes.Length; ++i)
        {
            if (_random.NextDouble() < mutationRate)
            {
                Genes[i] = _randomGene();
            }
        }
    }
}