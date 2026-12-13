using UnityEngine;

public class CriminalGameState
{
    public int ID { get; private set; }

    private bool _inCitizenKillRange;
    private bool _isBeingChasedByPolice;
    private bool _isBeingWatchedByPolice;
    private bool _canHide;
    private bool _isHiding;

    private Simulation.ClosestCitizenRange _closestCitizenRange;
    private Simulation.ClosestPoliceRange _closestPoliceRange;

    public void Update(int stateBoolData, Simulation.ClosestCitizenRange closestCitizenRange, Simulation.ClosestPoliceRange closestPoliceRange)
    {
        _inCitizenKillRange         = ((stateBoolData >> 0) & 1) == 1;
        _isBeingChasedByPolice      = ((stateBoolData >> 1) & 1) == 1;
        _isBeingWatchedByPolice     = ((stateBoolData >> 2) & 1) == 1;
        _canHide                    = ((stateBoolData >> 3) & 1) == 1;
        _isHiding                   = ((stateBoolData >> 4) & 1) == 1;

        _closestCitizenRange        = closestCitizenRange;
        _closestPoliceRange         = closestPoliceRange;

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

        idData |= 1 << (5 + (int)_closestCitizenRange);
        idData |= 1 << (8 + (int)_closestPoliceRange);

        ID = idData;
    }
}