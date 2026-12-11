using System;
using System.Collections.Generic;

[Serializable]
public class GeneticAlgorithmSaveData<T>
{
    public List<T[]> PopulationGenes;
    public uint Generation;
}