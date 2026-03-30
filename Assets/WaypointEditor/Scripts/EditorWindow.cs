using TMPro;
using UnityEngine;

public class EditorWindow : WorkshopWindow
{
    public EditorManager EditorManager;
    public TMP_InputField TitleInputField;
    public TMP_InputField ContentTextField;

    private PointOfInterestStruct _poiInfo;

    public override void FillData(PointOfInterestStruct poiInfo)
    {
        _poiInfo = poiInfo;
        TitleInputField.text = poiInfo.Title;
        ContentTextField.text = poiInfo.Description;
    }

    public void SavePOI()
    {
        _poiInfo.Title = TitleInputField.text;
        _poiInfo.Description = ContentTextField.text;

        EditorManager.SavePointOfInterest(_poiInfo);
        EditorManager.HidePOI();
    }

    public void DeletePOI()
    {
        EditorManager.DeletePointOfInterest(_poiInfo.Id);
        EditorManager.HidePOI();
    }

    public void Cancel()
    {
        EditorManager.HidePOI();
    }
}
