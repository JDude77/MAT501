using System;
using System.Collections.Generic;
using UnityEngine;

public class Criminal : MonoBehaviour
{
    public enum Action { None, Wander, MoveToClosestCitizen, KillClosestCitizen, RunAwayFromClosestPolice, HideFromPolice };

    private readonly float _speed = 1.0f;

    private int _kills = 0;
    private int _successfulHides = 0;

    private readonly List<uint> _criminalActions = new();
    private Action _updateAction;

    private uint _actionSize;
    private uint _stateSize;

    private readonly CriminalGameState _gameState = new();

    private void Awake()
    {
        _actionSize = (uint)Enum.GetNames(typeof(Action)).Length;
        _updateAction = Action.None;
    }

    public void Init(uint stateSize)
    {
        _kills = 0;
        _successfulHides = 0;

        _stateSize = stateSize;
    }

    public void SetGene(CriminalDNA<uint> geneData)
    {
        if (geneData.Genes.Length != _stateSize)
        {
            Debug.LogError("GeneData is not sufficient length for state size.\n\tGeneData: " + geneData.Genes.Length + "\n\tStateSize: " + _stateSize);
            return;
        }

        _criminalActions.Clear();

        for (int i = 0; i < _stateSize; ++i)
        {
            _criminalActions.Add(geneData.Genes[i]);
        }

        ApplyDNARange();
    }

    private void ApplyDNARange()
    {
        for (int i = 0; i < _criminalActions.Count; ++i)
        {
            _criminalActions[i] = _criminalActions[i] % _actionSize;
        }
    }

    public void SetGameState(int stateBoolBits, Vector2 targetPosition, Vector2 closestPolicePosition, Vector2 closestCitizenPosition)
    {
        _gameState.Update(stateBoolBits, targetPosition, closestPolicePosition, closestCitizenPosition);
    }

    public void SelectAction()
    {
        int gameStateID = _gameState.ID;
        if (gameStateID >= _criminalActions.Count)
        {
            Debug.LogError("Cannot select action for game state " + gameStateID);
            return;
        }

        SetAction((Action)_criminalActions[gameStateID]);
    }

    public int GetKills()
    {
        return _kills;
    }

    public int GetSuccessfulHides()
    {
        return _successfulHides;
    }

    public void SetAction(Action action)
    {
        _updateAction = action;
    }

    public void ApplyUpdateAction()
    {
        switch (_updateAction)
        {
            case Action.MoveToClosestCitizen:
                // TODO
                break;

            case Action.KillClosestCitizen:
                // TODO
                break;

            case Action.RunAwayFromClosestPolice:
                // TODO
                break;

            case Action.HideFromPolice:
                // TODO
                break;

            case Action.Wander:
                // TODO
                break;
        }
    }
}