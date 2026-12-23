using System;
using System.Collections.Generic;
using UnityEngine;

public class Simulation : MonoBehaviour
{
    public static readonly Dictionary<Criminal.Action, string> ActionStringMapping = new()
    {
        { Criminal.Action.None,                     "Action_None" },
        { Criminal.Action.Wander,                   "Action_Wander" },
        { Criminal.Action.MoveToClosestCitizen,     "Action_ApproachCitizen" },
        { Criminal.Action.KillClosestCitizen,       "Action_Kill" },
        { Criminal.Action.RunAwayFromClosestPolice, "Action_RunAway" },
        { Criminal.Action.HideFromPolice,           "Action_Hide" }
    };

    public enum ClosestCitizenRange { KillRange, Close, Far };
    public enum ClosestPoliceRange { KillRange, Close, Far };

    #region Genetic Algorithm Parameters
    [Header("Genetic Algorithm Parameters")]
    [SerializeField]
    [Range(0, 100)]
    private uint _populationSize = 50;

    [SerializeField]
    [Range(1, 100)]
    private uint _maxGenerations = 30;

    [SerializeField]
    [Range(1, 50)]
    private uint _maxNumSimulationSteps = 20;
    public static uint MaxSimulationSteps = 20;

    [SerializeField]
    [Range(0, 1)]
    private float _mutationRate = 0.01f;

    [SerializeField]
    [Range(0, 50)]
    private uint _bestIndexThreshold;
    
    private uint _currentSimulationStep = 0;
    private readonly uint _numPossibleMoves = (uint)ActionStringMapping.Count;
    #endregion

    #region Game Parameters
    [Header("Game Parameters")]

    [SerializeField]
    [Range(0.005f, 2.0f)]
    private float _simulationTimeScale;

    [SerializeField]
    [Range(1, 5)]
    [InspectorName("Number Of Simultaneous Citizens")]
    private uint _numCitizens;

    [SerializeField]
    [Range(1, 5)]
    [InspectorName("Number Of Simultaneous Police")]
    private uint _numPolice;

    [SerializeField]
    [Range(1, 3)]
    private uint _killRange;

    [SerializeField]
    [Range(1, 20)]
    private uint _sightRange;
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
    private readonly List<Criminal> _criminals = new();
    private readonly List<List<Police>> _police = new();
    private readonly List<List<Citizen>> _citizens = new();
    private uint _currentGeneration = 0;
    private uint _numStates;
    private bool _isSimulationRunning = false;
    private bool _simulationOngoing = false;

    private string _filePath;

    private void Start()
    {
        // Multiply by two for each on/off boolean in the game state
        _numStates = (uint)(Math.Pow(2, 7));

        _random = new();

        _geneticAlgorithm = new GeneticAlgorithm<uint>((int)_populationSize, (int)_numStates, _random, GetRandomGene, FitnessFunction, _bestIndexThreshold, _mutationRate);

        Time.timeScale = _simulationTimeScale;

        _filePath = Application.persistentDataPath + "/" + "GeneticSave";
    }

    private void Update()
    {
        if (_simulationOngoing)
        {
            _isSimulationRunning = !IsLevelComplete();

            if (_isSimulationRunning)
            {
                UpdateCriminals();
                UpdateCitizens();
                UpdatePolice();
                ++_currentSimulationStep;
            }
            else
            {
                _currentSimulationStep = 0;
                RemoveOldCitizens();
                RemoveOldPolice();

                _geneticAlgorithm.CreateNewGeneration();

                ++_currentGeneration;

                if (_currentGeneration >= _maxGenerations)
                {
                    RemoveOldCriminals();
                    _simulationOngoing = false;
                    return;
                }
                else
                {
                    CreateCriminalGeneration();
                    CreateCitizens();
                    CreatePolice();
                    _isSimulationRunning = true;
                }
            }
        }
    }

    public void StartSimulation()
    {
        Debug.Log($"[{nameof(Simulation)}][{nameof(StartSimulation)}] - SIMULATION STARTED MANUALLY");
        CreateCriminals();
        CreateCitizens();
        CreatePolice();
        _simulationOngoing = true;
        _isSimulationRunning = true;
        _currentGeneration = 0;
    }

    public void StopSimulation()
    {
        Debug.Log($"[{nameof(Simulation)}][{nameof(StopSimulation)}] - SIMULATION STOPPED MANUALLY");
        RemoveOldCriminals();
        RemoveOldCitizens();
        RemoveOldPolice();
        _simulationOngoing = false;
        _isSimulationRunning = false;
    }

    private bool IsLevelComplete()
    {
        bool allCriminalsDead = true;
        foreach (Criminal criminal in _criminals)
        {
            if (!criminal.GetIsDead())
            {
                allCriminalsDead = false;
                break;
            }
        }

        if (allCriminalsDead)
        {
            return true;
        }

        return _currentSimulationStep >= _maxNumSimulationSteps;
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
            criminal.SetGene(_geneticAlgorithm.Population[i]);

            _criminals.Add(criminal);
            if (i == 0)
            {
                _criminals[i].GetComponent<Criminal>().SetRender(true);
            }
        }
    }

    private void UpdateCriminals()
    {
        for (int i = 0; i < _criminals.Count; i++)
        {
            Criminal criminal       = _criminals[i];

            var citizen             = GetClosestCitizenToPoint(criminal.transform.position, i);
            var citizenPos          = citizen.transform.position;
            var police              = GetClosestPoliceToPoint(criminal.transform.position, i);
            var policePos           = police.transform.position;

            Vector2 posVec          = new(criminal.transform.position.x, criminal.transform.position.y);
            Vector2 cPosVec         = new(citizenPos.x, citizenPos.y);
            Vector2 pPosVec         = new(policePos.x, policePos.y);

            float citizenDistance   = Vector2.Distance(posVec, cPosVec);
            float policeDistance    = Vector2.Distance(posVec, pPosVec);

            bool isHiding           = criminal.GetIsHiding();
            bool isBeingChased      = police.GetIsPursuingCriminal();
            bool isAlertingPolice   = criminal.GetIsAlertingPolice();

            ClosestCitizenRange citizenRange    = ConvertCitizenDistanceToRange(citizenDistance);
            ClosestPoliceRange policeRange      = ConvertPoliceDistanceToRange(policeDistance);
            bool canHide                        = policeRange == ClosestPoliceRange.Far;
            bool beingWatched                   = policeRange < ClosestPoliceRange.Far;
            bool isInPoliceKillRange            = policeRange == ClosestPoliceRange.KillRange;
            bool isInCitizenRange               = citizenRange == ClosestCitizenRange.KillRange;

            int stateBoolData = 0;
            stateBoolData |= (isBeingChased ? 1 : 0)        << 0;
            stateBoolData |= (beingWatched ? 1 : 0)         << 1;
            stateBoolData |= (canHide ? 1 : 0)              << 2;
            stateBoolData |= (isHiding ? 1 : 0)             << 3;
            stateBoolData |= (isAlertingPolice ? 1 : 0)     << 4;
            stateBoolData |= (isInPoliceKillRange ? 1 : 0)  << 5;
            stateBoolData |= (isInCitizenRange ? 1 : 0)     << 6;

            criminal.SetGameState(stateBoolData, citizenPos, policePos, citizen);

            criminal.SelectAction();

            criminal.ApplyUpdateAction();
        }
    }

    private void RemoveOldCriminals()
    {
        for (int i = 0; i < _criminals.Count; ++i)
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
            _police.Add(new());
            for (int j = 0; j < _numPolice; ++j)
            {
                GameObject policeGameObject = Instantiate(_policePrefab, _policeSpawnPoints[j % (int)_policeSpawnPoints.Count].transform.position, Quaternion.identity);

                _police[i].Add(policeGameObject.GetComponent<Police>());

                if (i == 0)
                {
                    _police[i][j].GetComponent<Police>().SetRender(true);
                }

                _police[i][j].Init(_criminals[i]);
            }
        }
    }

    private void UpdatePolice()
    {
        for (int i = 0; i < _police.Count; ++i)
        {
            for (int j = 0; j < _police[i].Count; ++j)
            {
                _police[i][j].UpdateFSM();
            }
        }
    }

    private void RemoveOldPolice()
    {
        for (int i = 0; i < _police.Count; ++i)
        {
            for (int j = _police[i].Count - 1; j >= 0; --j)
            {
                Destroy(_police[i][j].gameObject);
            }

            _police[i].Clear();
        }

        _police.Clear();
    }

    private ClosestPoliceRange ConvertPoliceDistanceToRange(float policeDistance)
    {
        ClosestPoliceRange policeRange;
        if (policeDistance <= _killRange)
        {
            policeRange = ClosestPoliceRange.KillRange;
        }
        else if (policeDistance > _killRange && policeDistance <= _sightRange)
        {
            policeRange = ClosestPoliceRange.Close;
        }
        else
        {
            policeRange = ClosestPoliceRange.Far;
        }

        return policeRange;
    }
    #endregion

    #region Citizens
    private void CreateCitizens()
    {
        for (int i = 0; i < _populationSize; ++i)
        {
            _citizens.Add(new());
            for (int j = 0; j < _numCitizens; ++j)
            {
                CreateCitizen(i, j);
            }
        }
    }

    private void CreateCitizen(int simIndex, int citIndex)
    {
        GameObject citizenGameObject = Instantiate(_citizenPrefab, _citizenSpawnPoints[citIndex % (int)_citizenSpawnPoints.Count].transform.position, Quaternion.identity);

        if (_citizens[simIndex].Count < citIndex + 1)
        {
            _citizens[simIndex].Add(citizenGameObject.GetComponent<Citizen>());
        }
        else
        {
            _citizens[simIndex][citIndex] = citizenGameObject.GetComponent<Citizen>();
        }

        if (simIndex == 0)
        {
            _citizens[simIndex][citIndex].GetComponent<Citizen>().SetRender(true);
        }
    }

    private void UpdateCitizens()
    {
        for (int i = 0; i < _citizens.Count; ++i)
        {
            for (int j = 0; j < _citizens[i].Count; ++j)
            {
                if (_citizens[i][j])
                {
                    _citizens[i][j].UpdateCitizenWander();
                }
                else
                {
                    CreateCitizen(i, j);
                }
            }
        }
    }

    private void RemoveOldCitizens()
    {
        for (int i = 0; i < _citizens.Count; ++i)
        {
            for (int j = _citizens[i].Count - 1; j >= 0; --j)
            {
                if (_citizens[i][j])
                {
                    Destroy(_citizens[i][j].gameObject);
                }
            }

            _citizens[i].Clear();
        }

        _citizens.Clear();
    }

    private ClosestCitizenRange ConvertCitizenDistanceToRange(float citizenDistance)
    {
        ClosestCitizenRange citizenRange;
        if (citizenDistance <= _killRange)
        {
            citizenRange = ClosestCitizenRange.KillRange;
        }
        else if (citizenDistance > _killRange && citizenDistance <= _sightRange)
        {
            citizenRange = ClosestCitizenRange.Close;
        }
        else
        {
            citizenRange = ClosestCitizenRange.Far;
        }

        return citizenRange;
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

        Criminal criminal = _criminals[index];
        if (!criminal)
        {
            Debug.LogError($"[{nameof(Simulation)}][{nameof(FitnessFunction)}] - Failed to get Criminal at index {index}");
            return -1;
        }

        score += criminal.GetSuccessfulHides();
        score += criminal.GetKills();
        score += criminal.GetLifetime();

        score -= criminal.GetFailedKills();
        score -= criminal.GetFailedHides();
        //for (int i = 0; i < _geneticAlgorithm.Population[index].Genes.Length; ++i)
        //{
        //    //TODO
        //}

        return score;
    }
    #endregion
}