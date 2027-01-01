using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class RopeDartStatusUI : MonoBehaviour
{
    private static RopeDartSystem _ropeDartSystem;
    public void Initialize(RopeDartSystem system) => _ropeDartSystem = system;

    [SerializeField] private GameObject _barSegmentContainer;
    [SerializeField] private GameObject _glowContainer;
    [SerializeField] private RopeDartCapsuleData _capsuleData;

    private List<Image> _bindingImages = new List<Image>();
    private List<Image> _glowImages = new List<Image>();

    // Debug text fields
    [SerializeField] private TextMeshProUGUI _bindingStackText;
    [SerializeField] private TextMeshProUGUI _stateText;
    [SerializeField] private TextMeshProUGUI _unitCostText;

    void Awake()
    {
        _bindingImages = new List<Image>(_barSegmentContainer.GetComponentsInChildren<Image>()
                                         .Where(img => img.gameObject != _barSegmentContainer).ToArray());
        _glowImages = new List<Image>(_glowContainer.GetComponentsInChildren<Image>()
                                         .Where(img => img.gameObject != _glowContainer).ToArray());
    }

    void Update()
    {
        // if (_bindingStackText != null) _bindingStackText.text = $"Binding: {BindingStack.Instance.CurrentBindingsToString()}";
        // string stateText = $"State: S:{(RopeDartManager.Instance.IsLeadSide ? "L" : "A")}";
        // if (_stateText != null) _stateText.text = stateText;
        // if (_unitCostText != null) _unitCostText.text = $"Unit Cost: {BindingStack.Instance.GetAllTotalUnitCost()}/{BindingStack.MaxAllBindUnits}";
    }

    public void UpdateStatusUI()
    {
        int segmentIndex = 0;

        foreach (BindingStackElement binding in _ropeDartSystem.CurrentState.BindingStack)
        {
            for (int i = 0; i < binding.UnitCost; i++)
            {
                if (segmentIndex >= _bindingImages.Count) break;

                _bindingImages[segmentIndex].sprite = _capsuleData.GetSprite(binding.ID, segmentIndex);
                segmentIndex++;
            }
        }

        for (int i = segmentIndex; i < _bindingImages.Count; i++)
        {
            _bindingImages[i].sprite = _capsuleData.GetSprite(BindingID.Idle, i);
        }

        // subtract 1 from binding stack indices because binding stack always starts with idle at index 0
        int glowStartIndex = _ropeDartSystem.CurrentState.PrimedBindingRange.start - 1;
        int glowEndIndex = _ropeDartSystem.CurrentState.PrimedBindingRange.end - 1;

        for (int i = 0; i < _glowImages.Count; i++)
        {
            _glowImages[i].enabled = i >= glowStartIndex && i <= glowEndIndex;
        }
    }
}
