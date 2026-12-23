using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Police : MonoBehaviour
{
    public enum PoliceState { Wander, Pursuit, Killing }

    private PoliceState _state = PoliceState.Wander;
    private float _speed = 0.75f;

    private Vector2 _topLeftBounds;
    private Vector2 _bottomRightBounds;
    private bool _render = false;

    private Criminal _criminal;

    public void SetRender(bool render)
    {
        _render = render;
        GetComponent<SpriteRenderer>().enabled = _render;
    }

    private void Awake()
    {
        GameObject bounds = GameObject.FindGameObjectWithTag("Bounds");
        _topLeftBounds = (Vector2)bounds.transform.position - (Vector2)bounds.transform.lossyScale * 0.5f;
        _bottomRightBounds = (Vector2)bounds.transform.position + (Vector2)bounds.transform.lossyScale * 0.5f;
        
        GetComponent<SpriteRenderer>().enabled = _render;
    }

    public void Init(Criminal criminal)
    {
        _criminal = criminal;
    }

    private void SetState(PoliceState state)
    {
        Debug.Log($"[{nameof(Police)}][{nameof(SetState)}] - NEW STATE: {state}");
        _state = state;
    }

    private void UpdateState()
    {
        switch (_state)
        {
            case PoliceState.Wander:
                if (_criminal.GetIsAlertingPolice())
                {
                    if (!_criminal.GetIsHiding())
                    {
                        if (_criminal.GetIsInPoliceKillRange())
                        {
                            SetState(PoliceState.Killing);
                        }
                        else
                        {
                            SetState(PoliceState.Pursuit);
                        }
                    }
                }
                break;

            case PoliceState.Pursuit:
                if (_criminal.GetIsHiding())
                {
                    SetState(PoliceState.Wander);
                }
                else
                {
                    if (_criminal.GetIsInPoliceKillRange())
                    {
                        SetState(PoliceState.Killing);
                    }
                }
                break;

            case PoliceState.Killing:
                if (_criminal.GetIsHiding())
                {
                    SetState(PoliceState.Wander);
                }
                else if (!_criminal.GetIsInPoliceKillRange())
                {
                    SetState(PoliceState.Pursuit);
                }
                break;
        }
    }

    public void UpdateFSM()
    {
        switch (_state)
        {
            case PoliceState.Wander:
                var wanderDir = UnityEngine.Random.insideUnitCircle * _speed;
                transform.position = (Vector2)math.clamp(new Vector2(transform.position.x + wanderDir.x, transform.position.y + wanderDir.y), _topLeftBounds, _bottomRightBounds);
                break;

            case PoliceState.Pursuit:
                var moveDir = (_criminal.transform.position - transform.position).normalized * _speed;
                transform.position = (Vector2)math.clamp(new Vector2(transform.position.x + moveDir.x, transform.position.y + moveDir.y), _topLeftBounds, _bottomRightBounds);
                break;

            case PoliceState.Killing:
                _criminal.Kill();
                break;
        }

        UpdateState();
    }

    public bool GetIsPursuingCriminal()
    {
        return _state > PoliceState.Pursuit;
    }


}