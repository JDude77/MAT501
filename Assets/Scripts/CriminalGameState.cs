using UnityEngine;

public class CriminalGameState
{
    public int ID { get; private set; }

    private bool _inCitizenKillRange;
    private bool _isBeingChasedByPolice;
    private bool _isBeingWatchedByPolice;
    private bool _canHide;
    private bool _isHiding;

    private Vector2 _targetPosition;
    private Vector2 _closestPolicePosition;
    private Vector2 _closestCitizenPosition;

    public void Update(int stateBoolData, Vector2 targetPosition, Vector2 closestPolicePosition, Vector2 closestCitizenPosition)
    {
        _inCitizenKillRange         = ((stateBoolData >> 0) & 1) == 1;
        _isBeingChasedByPolice      = ((stateBoolData >> 1) & 1) == 1;
        _isBeingWatchedByPolice     = ((stateBoolData >> 2) & 1) == 1;
        _canHide                    = ((stateBoolData >> 3) & 1) == 1;
        _isHiding                   = ((stateBoolData >> 4) & 1) == 1;

        _targetPosition             = targetPosition;
        _closestPolicePosition      = closestPolicePosition;
        _closestCitizenPosition     = closestCitizenPosition;

        SetID();
    }

    private void SetID()
    {
        int bools = 0;
        bools |= (_inCitizenKillRange ? 1 : 0) << 0;
        bools |= (_isBeingChasedByPolice ? 1 : 0) << 1;
        bools |= (_isBeingWatchedByPolice ? 1 : 0) << 2;
        bools |= (_canHide ? 1 : 0) << 3;
        bools |= (_isHiding ? 1 : 0) << 4;

        ID = (int)(bools * _targetPosition.x * _targetPosition.y + _closestCitizenPosition.x * _closestCitizenPosition.y + _closestPolicePosition.x * _closestPolicePosition.y);
    }
}