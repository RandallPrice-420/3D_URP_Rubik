using System;
using TMPro;
using UnityEngine;


[RequireComponent(typeof(TMP_Text))]
public class LinkHandlerForTMPTextHover : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // Public Static Events:
    // ---------------------
    //   OnCloseTooltipEvent
    //   OnHoverOnLinkEvent
    // -------------------------------------------------------------------------

    #region .  Public Events  .

    public static event Action                  OnCloseTooltipEvent = delegate { };
    public static event Action<string, Vector3> OnHoverOnLinkEvent  = delegate { };

    #endregion

    private Camera        _cameraToUse;
    private Canvas        _canvasToCheck;
    private int           _currentlyActiveLinkedElement;
    private RectTransform _textBoxRectTransform;
    private TMP_Text      _tmpTextBox;




    private void Awake()
    {
        _canvasToCheck        = GetComponentInParent<Canvas>();
        _textBoxRectTransform = GetComponent<RectTransform>();
        _tmpTextBox           = GetComponent<TMP_Text>();

        _cameraToUse = (_canvasToCheck.renderMode == RenderMode.ScreenSpaceOverlay)
                     ? null
                     : _canvasToCheck.worldCamera;

    }   // Awake()


    private void CheckForLinkAtMousePosition()
    {
        // For new input system
        //Vector3 mousePosition = Mouse.current.position.ReadValue();

        // For old input system use this, rest stays the same:
        Vector3 mousePosition = new(Input.mousePosition.x, Input.mousePosition.y, 0);

        bool isIntersectingRectTransform = TMP_TextUtilities.IsIntersectingRectTransform(_textBoxRectTransform, mousePosition, _cameraToUse);

        if (!isIntersectingRectTransform)
        {
            return;
        }

        int intersectingLink = TMP_TextUtilities.FindIntersectingLink(_tmpTextBox, mousePosition, _cameraToUse);

        if (_currentlyActiveLinkedElement != intersectingLink)
        {
            OnCloseTooltipEvent?.Invoke();
        }

        if (intersectingLink == -1)
        {
            return;
        }

        TMP_LinkInfo linkInfo = _tmpTextBox.textInfo.linkInfo[intersectingLink];

        OnHoverOnLinkEvent?.Invoke(linkInfo.GetLinkID(), mousePosition);
        _currentlyActiveLinkedElement = intersectingLink;

    }   // CheckForLinkAtMousePosition()


    private void Update()
    {
        CheckForLinkAtMousePosition();

    }   // Update()


}   // class LinkHandlerForTMPTextHover
