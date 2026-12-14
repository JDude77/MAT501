using Unity.Mathematics;
using UnityEngine;

public class Police : MonoBehaviour
{
    private enum PoliceState { Wander, Pursuit, Killing }

    private PoliceState _state = PoliceState.Wander;
    private float _speed = 0.75f;

    private Vector2 _topLeftBounds;
    private Vector2 _bottomRightBounds;

    private void Awake()
    {
        GameObject bounds = GameObject.FindGameObjectWithTag("Bounds");
        _topLeftBounds = (Vector2)bounds.transform.position - (Vector2)bounds.transform.lossyScale * 0.5f;
        _bottomRightBounds = (Vector2)bounds.transform.position + (Vector2)bounds.transform.lossyScale * 0.5f;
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
                break;
            case PoliceState.Killing:
                break;
        }
        //TODO
    }
}