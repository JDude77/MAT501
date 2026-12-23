using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Criminal : MonoBehaviour
{
    public enum Action { None, Wander, MoveToClosestCitizen, KillClosestCitizen, RunAwayFromClosestPolice, HideFromPolice };

    private readonly float _speed = 0.9f;

    private int _successfulKills = 0;
    private int _unsuccessfulKills = 0;
    private int _successfulHides = 0;
    private int _unsuccessfulHides = 0;

    private readonly List<uint> _criminalActions = new();
    private Action _updateAction;

    private uint _actionSize;
    private uint _stateSize;

    private bool _isBeingChasedByPolice;
    private bool _isBeingWatchedByPolice;
    private bool _canHide;
    private bool _isHiding;
    private bool _isAlertingPolice;
    private bool _isInPoliceKillRange;
    private bool _isInCitizenKillRange;
    private bool _isDead;
    private float _lifetime;

    private Vector2 _topLeftBounds;
    private Vector2 _bottomRightBounds;

    private bool _render = false;

    public void SetRender(bool render)
    {
        _render = render;
        GetComponent<SpriteRenderer>().enabled = _render;
    }

    private readonly CriminalGameState _gameState = new();

    private void Awake()
    {
        _actionSize = (uint)Enum.GetNames(typeof(Action)).Length;
        _updateAction = Action.None;

        GameObject bounds = GameObject.FindGameObjectWithTag("Bounds");
        _topLeftBounds      = (Vector2)bounds.transform.position - (Vector2)bounds.transform.lossyScale * 0.5f;
        _bottomRightBounds  = (Vector2)bounds.transform.position + (Vector2)bounds.transform.lossyScale * 0.5f;

        GetComponent<SpriteRenderer>().enabled = _render;
    }

    public void Init(uint stateSize)
    {
        _successfulKills = 0;
        _unsuccessfulKills = 0;
        _successfulHides = 0;
        _unsuccessfulHides = 0;
        _isBeingChasedByPolice = false;
        _isHiding = false;
        _isDead = false;
        _isAlertingPolice = false;
        _updateAction = Action.None;

        _stateSize = stateSize;
    }

    public void SetGene(DNA<uint> geneData)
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

    public void SetGameState(int stateBoolBits, Vector2 closestCitizenPosition, Vector2 closestPolicePosition, Citizen closestCitizen)
    {
        _gameState.Update(stateBoolBits, closestCitizenPosition, closestPolicePosition, closestCitizen);
    }

    public void SelectAction()
    {
        _gameState.UnpackIDData(out bool chased, out bool watched, out bool hide, out bool hiding, out bool alerting, out bool policeKillRange, out bool citizenKillRange);

        int action = 0;
        action |= (chased ? 1 : 0)              << 0;
        action |= (watched ? 1 : 0)             << 1;
        action |= (hide ? 1 : 0)                << 2;
        action |= (hiding ? 1 : 0)              << 3;
        action |= (alerting ? 1 : 0)            << 4;
        action |= (policeKillRange ? 1 : 0)     << 5;
        action |= (citizenKillRange ? 1 : 0)    << 6;

        Debug.Log($"[{nameof(Criminal)}][{nameof(SelectAction)}] - ACTION INT: {action} - ACTIONS LENGTH: {_criminalActions.Count}");

        SetAction((Action)_criminalActions[action % (int)_stateSize]);
    }

    public int GetKills()
    {
        return _successfulKills;
    }

    public int GetSuccessfulHides()
    {
        return _successfulHides;
    }

    public void SetAction(Action action)
    {
        _updateAction = action;
    }

    public void Kill()
    {
        _isDead = true;
    }

    public void ApplyUpdateAction()
    {
        if (_isDead)
        {
            return;
        }

        _gameState.UnpackIDData(out _isBeingChasedByPolice, out _isBeingWatchedByPolice, out _canHide, out _isHiding, out _isAlertingPolice, out _isInPoliceKillRange, out _isInCitizenKillRange);

        _isHiding = false;
        _isBeingChasedByPolice = false;
        _isAlertingPolice = false;

        switch (_updateAction)
        {
            case Action.MoveToClosestCitizen:
                transform.position = _gameState.ClosestCitizenPosition;
                break;

            case Action.KillClosestCitizen:
                if (_isInPoliceKillRange)
                {
                    _gameState.ClosestCitizen.Kill();
                    _isAlertingPolice = true;
                    ++_successfulKills;
                }
                else
                {
                    ++_unsuccessfulKills;
                }
                break;

            case Action.RunAwayFromClosestPolice:
                var runDir = (Vector2)transform.position - _gameState.ClosestPolicePosition;
                runDir.Normalize();
                runDir *= _speed;
                transform.position = (Vector2)math.clamp(new Vector2(transform.position.x + runDir.x, transform.position.y + runDir.y), _topLeftBounds, _bottomRightBounds);
                break;

            case Action.HideFromPolice:
                if (!_isBeingWatchedByPolice)
                {
                    _isHiding = true;
                    ++_successfulHides;
                }
                else
                {
                    ++_unsuccessfulHides;
                }
                break;

            case Action.Wander:
                var wanderDir = UnityEngine.Random.insideUnitCircle * _speed;
                transform.position = (Vector2)math.clamp(new Vector2(transform.position.x + wanderDir.x, transform.position.y + wanderDir.y), _topLeftBounds, _bottomRightBounds);
                break;
        }
    }

    public bool GetIsHiding()
    {
        return _isHiding;
    }

    public bool GetIsBeingChased()
    {
        return _isBeingChasedByPolice;
    }

    public bool GetIsDead()
    {
        return _isDead;
    }

    public bool GetIsAlertingPolice()
    {
        return _isAlertingPolice;
    }

    public float GetLifetime()
    {
        return _lifetime;
    }

    public float GetFailedKills()
    {
        return _unsuccessfulKills;
    }

    public float GetFailedHides()
    {
        return _unsuccessfulHides;
    }

    public bool GetIsInPoliceKillRange()
    {
        return _isInPoliceKillRange;
    }
}