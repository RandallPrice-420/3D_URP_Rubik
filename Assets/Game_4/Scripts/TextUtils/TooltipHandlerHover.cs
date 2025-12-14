using System.Collections.Generic;
using TMPro;
using UnityEngine;


// -----------------------------------------------------------------------------
// This class is used to handle the display of tooltips in your Unity project.
// It should be placed on the canvas your Tooltip is located on.
// -----------------------------------------------------------------------------

public class TooltipHandlerHover : MonoBehaviour
{
    [SerializeField] private List<TooltipInfos> tooltipContentList;
    [SerializeField] private GameObject tooltipContainer;


    private TMP_Text _tooltipDescriptionTMP;



    private void Awake()
    {
        _tooltipDescriptionTMP = tooltipContainer.GetComponentInChildren<TMP_Text>();

    }   // Awake()


    public void CloseTooltip()
    {
        if (tooltipContainer.activeInHierarchy)
        {
            tooltipContainer.SetActive(false);
        }

    }   // CloseTooltip()


    private void GetTooltipInfo(string keyword, Vector3 mousePos)
    {
        foreach (var entry in tooltipContentList)
        {
            if (entry.Keyword == keyword)
            {
                if (!tooltipContainer.activeInHierarchy)
                {
                    tooltipContainer.transform.position = mousePos + new Vector3(0, 350, 0); // This offset is an example, you'll probably need to find your own best fitting value.
                    tooltipContainer.SetActive(true);
                }

                _tooltipDescriptionTMP.text = entry.Description;

                return;
            }
        }

        Debug.Log($"Keyword: {keyword} not found");

    }   // GetTooltipInfo()


    private void OnDisable()
    {
        LinkHandlerForTMPTextHover.OnHoverOnLinkEvent  -= GetTooltipInfo;
        LinkHandlerForTMPTextHover.OnCloseTooltipEvent -= CloseTooltip;

    }   // OnDisable()

    private void OnEnable()
    {
        LinkHandlerForTMPTextHover.OnHoverOnLinkEvent  += GetTooltipInfo;
        LinkHandlerForTMPTextHover.OnCloseTooltipEvent += CloseTooltip;

    }   // OnDisable()


}   // class TooltipHandlerHover
