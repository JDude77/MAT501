using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Simulation : MonoBehaviour
{
    public readonly Dictionary<Criminal.Action, string> ActionStringMapping = new()
    {
        { Criminal.Action.None,                     "Action_None" },
        { Criminal.Action.Wander,                   "Action_Wander" },
        { Criminal.Action.MoveToClosestCitizen,     "Action_ApproachCitizen" },
        { Criminal.Action.KillClosestCitizen,       "Action_Kill" },
        { Criminal.Action.RunAwayFromClosestPolice, "Action_RunAway" },
        { Criminal.Action.HideFromPolice,           "Action_Hide" }
    };

    #region Genetic Algorithm Parameters
    [Header("Genetic Algorithm Parameters")]
    [SerializeField]
    [Range(0, 100)]
    private uint _populationSize = 50;

    [SerializeField]
    [Range(1, 50)]
    private uint _maxNumSimulationSteps = 20;

    [SerializeField]
    [Range(1, 50)]
    private uint _numPossibleMoves = 10;

    [SerializeField]
    [Range(0, 1)]
    private float _mutationRate = 0.01f;

    [SerializeField]
    [Range(0, 50)]
    private uint _bestIndexThreshold;
    #endregion

    #region Game Parameters
    [Header("Game Parameters")]

    [SerializeField]
    [Range(1, 100)]
    private uint _simulationTimeScale;

    [SerializeField]
    [Range(1, 5)]
    [InspectorName("Number Of Simultaneous Citizens")]
    private uint _numCitizens;

    [SerializeField]
    [Range(1, 5)]
    [InspectorName("Number Of Simultaneous Police")]
    private uint _numPolice;
    #endregion

    #region Game Prefabs
    [Header("Game Prefabs")]
    [SerializeField]
    private GameObject _criminalPrefab;

    [SerializeField]
    private GameObject _policePrefab;

    [SerializeField]
    private GameObject _citizenPrefab;
    #endregion

    #region Spawn Points
    [Header("Spawn Point Markers")]
    [SerializeField]
    private GameObject _criminalSpawnPoint;

    [SerializeField]
    private List<GameObject> _policeSpawnPoints;

    [SerializeField]
    private List<GameObject> _citizenSpawnPoints;
    #endregion

    private System.Random _random;
    private GeneticAlgorithm<uint> _geneticAlgorithm;
    private readonly List<Criminal> _criminals;
    private readonly List<List<Police>> _police;
    private readonly List<List<Citizen>> _citizens;
    private uint _currentGeneration = 0;
    private uint _numStates;
    private bool _isSimulationRunning = false;

    [SerializeField]
    private string _filePath;

    private void Start()
    {
        _random = new();

        _geneticAlgorithm = new GeneticAlgorithm<uint>((int)_populationSize, (int)_maxNumSimulationSteps, _random, GetRandomGene, FitnessFunction, _bestIndexThreshold, _mutationRate);

        _filePath = Application.persistentDataPath + "/" + "GeneticSave";
    }

    #region Criminals
    private void CreateCriminalGeneration()
    {
        RemoveOldCriminals();
        CreateCriminals();
    }

    private void CreateCriminals()
    {
        for (int i = 0; i < _populationSize; ++i)
        {
            GameObject criminalGameObject = Instantiate(_criminalPrefab, _criminalSpawnPoint.transform.position, Quaternion.identity);
            Criminal criminal = criminalGameObject.GetComponent<Criminal>();
            criminal.Init(_numStates);
            criminal.SetGene((CriminalDNA<uint>)_geneticAlgorithm.Population[i]);

            _criminals.Add(criminal);
        }
    }

    private void UpdateCriminals()
    {
        foreach (Criminal criminal in _criminals)
        {
            criminal.ApplyUpdateAction();
        }
    }

    private void RemoveOldCriminals()
    {
        for (int i = _criminals.Count; i >= 0; --i)
        {
            Destroy(_criminals[i].gameObject);
        }

        _criminals.Clear();
    }
    #endregion

    #region Police
    private void CreatePolice()
    {
        for (int i = 0; i < _populationSize; ++i)
        {
            for (int j = 0; j > _numPolice; ++j)
            {
                GameObject policeGameObject = Instantiate(_policePrefab, _policeSpawnPoints[j % (int)_numPolice].transform.position, Quaternion.identity);

                _police[i].Add(policeGameObject.GetComponent<Police>());
            }
        }
    }

    private void UpdatePolice()
    {
        //TODO
    }

    private void RemoveOldPolice()
    {
        for (int i = _police.Count; i >= 0; --i)
        {
            for (int j = _police[i].Count; j >= 0; --j)
            {
                Destroy(_police[i][j].gameObject);
            }

            _police[i].Clear();
        }

        _police.Clear();
    }
    #endregion

    #region Citizens
    private void CreateCitizens()
    {
        for (int i = 0; i < _populationSize; ++i)
        {
            for (int j = 0; j > _numCitizens; ++j)
            {
                GameObject citizenGameObject = Instantiate(_citizenPrefab, _citizenSpawnPoints[j % (int)_numCitizens].transform.position, Quaternion.identity);

                _citizens[i].Add(citizenGameObject.GetComponent<Citizen>());
            }
        }
    }

    private void UpdateCitizens()
    {
        //TODO
    }

    private void RemoveOldCitizens()
    {
        for (int i = _citizens.Count; i >= 0; --i)
        {
            for (int j = _citizens[i].Count; j >= 0; --j)
            {
                Destroy(_citizens[i][j].gameObject);
            }

            _citizens[i].Clear();
        }

        _citizens.Clear();
    }
    #endregion

    #region Shared
    private Criminal GetClosestCriminalToPoint(Vector2 position, int listIndex)
    {
        if (listIndex >= _criminals.Count)
        {
            Debug.LogError($"[{nameof(Simulation)}][{nameof(GetClosestCriminalToPoint)}] - ListIndex {listIndex} out of Criminal range count of {_criminals.Count}");
            return new();
        }

        // Can copy the logic from the others here if we do multiple criminals per simulation

        return _criminals[listIndex];
    }

    private Police GetClosestPoliceToPoint(Vector2 position, int listIndex)
    {
        if (listIndex >= _police.Count)
        {
            Debug.LogError($"[{nameof(Simulation)}][{nameof(GetClosestPoliceToPoint)}] - ListIndex {listIndex} out of Police range count of {_police.Count}");
            return new();
        }

        float closestDistance = float.MaxValue;
        int closestIndex = 0;

        for (int i = 0; i < _police[listIndex].Count; ++i)
        {
            if (!_police[listIndex][i])
            {
                continue;
            }

            float x1, x2, y1, y2;
            x1 = position.x;
            y1 = position.y;
            x2 = _police[listIndex][i].transform.position.x;
            y2 = _police[listIndex][i].transform.position.y;

            float distance = MathF.Sqrt(((x2 - x1) * (x2 - x1)) + (y2 - y1) * (y2 - y1));
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        return _police[listIndex][closestIndex];
    }

    private Citizen GetClosestCitizenToPoint(Vector2 position, int listIndex)
    {
        if (listIndex >= _citizens.Count)
        {
            Debug.LogError($"[{nameof(Simulation)}][{nameof(GetClosestCitizenToPoint)}] - ListIndex {listIndex} out of Citizen range count of {_citizens.Count}");
            return new();
        }

        float closestDistance = float.MaxValue;
        int closestIndex = 0;

        for (int i = 0; i < _citizens[listIndex].Count; ++i)
        {
            if (!_citizens[listIndex][i])
            {
                continue;
            }

            float x1, x2, y1, y2;
            x1 = position.x;
            y1 = position.y;
            x2 = _citizens[listIndex][i].transform.position.x;
            y2 = _citizens[listIndex][i].transform.position.y;

            float distance = MathF.Sqrt(((x2 - x1) * (x2 - x1)) + (y2 - y1) * (y2 - y1));
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        return _citizens[listIndex][closestIndex];
    }
    #endregion

    #region Genetic Algorithm Functions
    private uint GetRandomGene()
    {
        return (uint)_random.Next((int)_numPossibleMoves);
    }

    private float FitnessFunction(int index)
    {
        float score = 0.0f;

        for (int i = 0; i < _geneticAlgorithm.Population[index].Genes.Length; ++i)
        {
            //TODO
        }

        return score;
    }
    #endregion
}