using UnityEngine;

public class PointOfInterest : MonoBehaviour
{
    [SerializeField] private PointOfInterestStruct _data;

    public PointOfInterestStruct PointOfInterestData
    {
        get => _data;
        set
        {
            _data = value;
            SetGameObjectPositionByPOI();
        }
    }

    public void InitializePOI(int id, PositionStruct position)
    {
        PointOfInterestData = new PointOfInterestStruct(id, position);
    }

    private void SetGameObjectPositionByPOI()
    {
        var p = _data.Position;
        transform.position = new Vector3(p.x, 1.5f, p.y); // hauteur fixe
    }
}
