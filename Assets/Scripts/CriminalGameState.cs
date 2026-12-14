using UnityEngine;

public class CriminalGameState
{
    public int ID { get; private set; }

    private bool _inCitizenKillRange;
    private bool _isBeingChasedByPolice;
    private bool _isBeingWatchedByPolice;
    private bool _canHide;
    private bool _isHiding;
    private bool _isAlertingPolice;

    public Simulation.ClosestCitizenRange ClosestCitizenRange { get; private set; }
    public Simulation.ClosestPoliceRange ClosestPoliceRange { get; private set; }

    public Vector2 ClosestPolicePosition { get; private set; }
    public Vector2 ClosestCitizenPosition { get; private set;}

    public Citizen ClosestCitizen { get; private set; }

    public void Update(int stateBoolData, Simulation.ClosestCitizenRange closestCitizenRange, Simulation.ClosestPoliceRange closestPoliceRange, Vector2 closestCitizenPosition, Vector2 closestPolicePosition, Citizen closestCitizen)
    {
        _inCitizenKillRange         = ((stateBoolData >> 0) & 1) == 1;
        _isBeingChasedByPolice      = ((stateBoolData >> 1) & 1) == 1;
        _isBeingWatchedByPolice     = ((stateBoolData >> 2) & 1) == 1;
        _canHide                    = ((stateBoolData >> 3) & 1) == 1;
        _isHiding                   = ((stateBoolData >> 4) & 1) == 1;
        _isAlertingPolice           = ((stateBoolData >> 5) & 1) == 1;

        ClosestCitizenRange        = closestCitizenRange;
        ClosestPoliceRange         = closestPoliceRange;

        ClosestPolicePosition       = closestPolicePosition;
        ClosestCitizenPosition      = closestCitizenPosition;

        ClosestCitizen              = closestCitizen;

        SetID();
    }

    private void SetID()
    {
        int idData = 0;

        idData |= (_inCitizenKillRange ? 1 : 0)     << 0;
        idData |= (_isBeingChasedByPolice ? 1 : 0)  << 1;
        idData |= (_isBeingWatchedByPolice ? 1 : 0) << 2;
        idData |= (_canHide ? 1 : 0)                << 3;
        idData |= (_isHiding ? 1 : 0)               << 4;
        idData |= (_isAlertingPolice ? 1 : 0)       << 5;

        idData |= 1 << (6 + (int)ClosestCitizenRange);
        idData |= 1 << (9 + (int)ClosestPoliceRange);

        ID = idData;
    }
}