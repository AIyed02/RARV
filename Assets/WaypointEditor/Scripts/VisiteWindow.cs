using TMPro;
using UnityEngine;

public class VisiteWindow : WorkshopWindow
{
    public TMP_Text TitleText;
    public TMP_Text ContentText;

    public override void FillData(PointOfInterestStruct poiInfo)
    {
        TitleText.text = poiInfo.Title;
        ContentText.text = poiInfo.Description;
    }
}