using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RopeDartCapsuleData", menuName = "RopeDart/CapsuleData")]
public class RopeDartCapsuleData : ScriptableObject
{
    [System.Serializable]
    public class BindingImagesList
    {
        public BindingID BindingEnum;
        public Sprite[] CapsuleSprites = new Sprite[3];
    }

    public List<BindingImagesList> BindingCapsuleImages;

    public Sprite GetSprite(BindingID bindingID, int index)
    {
        if (index < 0 || index >= 3)
        {
            Debug.LogWarning($"Index {index} is out of bounds for CapsuleSprites. Valid range is 0 to 2.");
            return null;
        }

        BindingImagesList bindingImages = BindingCapsuleImages.Find(b => b.BindingEnum == bindingID);
        if (bindingImages == null)
        {
            Debug.LogWarning($"No binding images found for CapsuleID: {bindingID}");
            return BindingCapsuleImages.Find(b => b.BindingEnum == BindingID.Idle)?.CapsuleSprites[index];
        }

        return bindingImages.CapsuleSprites[index];
    }
}
