using System;

public class CriminalDNA<T> : DNA<T>
{
    public CriminalDNA(int size, Random random, Func<T> randomGeneFunction, Func<int, float> calculateFitness, bool initGenes = true)
                : base(size, random, randomGeneFunction, calculateFitness, initGenes)
    {

    }
}