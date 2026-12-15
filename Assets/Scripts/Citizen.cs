using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Citizen : MonoBehaviour
{
    private Vector2 _topLeftBounds;
    private Vector2 _bottomRightBounds;
    private float _speed = 0.5f;
    private bool _render = false;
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
        GetComponent<Renderer>().enabled = _render;
    }

    public void Kill()
    {
        Destroy(this);
    }

    public void UpdateCitizenWander()
    {
        var wanderDir = UnityEngine.Random.insideUnitCircle * _speed;
        transform.position = (Vector2)math.clamp(new Vector2(transform.position.x + wanderDir.x, transform.position.y + wanderDir.y), _topLeftBounds, _bottomRightBounds);
    }
}