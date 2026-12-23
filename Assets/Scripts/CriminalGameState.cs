using UnityEngine;

public class CriminalGameState
{
    public int ID { get; private set; }

    private bool _isBeingChasedByPolice;
    private bool _isBeingWatchedByPolice;
    private bool _canHide;
    private bool _isHiding;
    private bool _isAlertingPolice;
    private bool _isInPoliceKillRange;
    private bool _isInCitizenKillRange;

    public Vector2 ClosestPolicePosition { get; private set; }
    public Vector2 ClosestCitizenPosition { get; private set;}

    public Citizen ClosestCitizen { get; private set; }

    public void Update(int stateBoolData, Vector2 closestCitizenPosition, Vector2 closestPolicePosition, Citizen closestCitizen)
    {
        _isBeingChasedByPolice      = ((stateBoolData >> 0) & 1) == 1;
        _isBeingWatchedByPolice     = ((stateBoolData >> 1) & 1) == 1;
        _canHide                    = ((stateBoolData >> 2) & 1) == 1;
        _isHiding                   = ((stateBoolData >> 3) & 1) == 1;
        _isAlertingPolice           = ((stateBoolData >> 4) & 1) == 1;
        _isInPoliceKillRange        = ((stateBoolData >> 5) & 1) == 1;
        _isInCitizenKillRange       = ((stateBoolData >> 6) & 1) == 1;

        ClosestPolicePosition       = closestPolicePosition;
        ClosestCitizenPosition      = closestCitizenPosition;

        ClosestCitizen              = closestCitizen;

        SetID();
    }

    private void SetID()
    {
        int idData = 0;

        idData |= (_isBeingChasedByPolice ? 1 : 0)  << 0;
        idData |= (_isBeingWatchedByPolice ? 1 : 0) << 1;
        idData |= (_canHide ? 1 : 0)                << 2;
        idData |= (_isHiding ? 1 : 0)               << 3;
        idData |= (_isAlertingPolice ? 1 : 0)       << 4;
        idData |= (_isInPoliceKillRange ? 1 : 0)    << 5;
        idData |= (_isInCitizenKillRange ? 1 : 0)   << 6;

        ID = idData;
    }

    public void UnpackIDData(out bool beingChased, out bool beingWatched, out bool canHide, out bool isHiding, out bool isAlerting, out bool policeKillRange, out bool citizenKillRange)
    {
        beingChased         = ((ID >> 0) & 1) == 1;
        beingWatched        = ((ID >> 1) & 1) == 1;
        canHide             = ((ID >> 2) & 1) == 1;
        isHiding            = ((ID >> 3) & 1) == 1;
        isAlerting          = ((ID >> 4) & 1) == 1;
        policeKillRange     = ((ID >> 5) & 1) == 1;
        citizenKillRange    = ((ID >> 6) & 1) == 1;
    }
}