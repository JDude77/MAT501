using UnityEngine;
using static Simulation;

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
        _isBeingChasedByPolice      = ((stateBoolData >> 0) & 1) == 1;
        _isBeingWatchedByPolice     = ((stateBoolData >> 1) & 1) == 1;
        _canHide                    = ((stateBoolData >> 2) & 1) == 1;
        _isHiding                   = ((stateBoolData >> 3) & 1) == 1;
        _isAlertingPolice           = ((stateBoolData >> 4) & 1) == 1;

        ClosestCitizenRange         = closestCitizenRange;
        ClosestPoliceRange          = closestPoliceRange;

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

        idData |= 1 << (5 + (int)ClosestCitizenRange);
        idData |= 1 << (8 + (int)ClosestPoliceRange);

        ID = idData;
    }

    public void UnpackIDData(out bool beingChased, out bool beingWatched, out bool canHide, out bool isHiding, out bool isAlerting, out ClosestCitizenRange citizenRange, out ClosestPoliceRange policeRange)
    {
        beingChased     = ((ID >> 0) & 1) == 1;
        beingWatched    = ((ID >> 1) & 1) == 1;
        canHide         = ((ID >> 2) & 1) == 1;
        isHiding        = ((ID >> 3) & 1) == 1;
        isAlerting      = ((ID >> 4) & 1) == 1;

        if (((ID >> 5) & 1) == 1)
        {
            citizenRange = ClosestCitizenRange.KillRange;
        }
        else if (((ID >> 6) & 1) == 1)
        {
            citizenRange = ClosestCitizenRange.Close;
        }
        else if (((ID >> 7) & 1) == 1)
        {
            citizenRange = ClosestCitizenRange.Far;
        }
        else
        {
            citizenRange = ClosestCitizenRange.Far;
        }

        if (((ID >> 8) & 1) == 1)
        {
            policeRange = ClosestPoliceRange.KillRange;
        }
        else if (((ID >> 9) & 1) == 1)
        {
            policeRange = ClosestPoliceRange.Close;
        }
        else if (((ID >> 10) & 1) == 1)
        {
            policeRange = ClosestPoliceRange.Far;
        }
        else
        {
            policeRange = ClosestPoliceRange.Far;
        }
    }
}