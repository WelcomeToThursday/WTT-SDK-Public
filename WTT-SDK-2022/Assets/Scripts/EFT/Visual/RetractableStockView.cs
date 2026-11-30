
using EFT.InventoryLogic;
using System;
using UnityEngine;

namespace EFT.Visual
{
  public class RetractableStockView : MonoBehaviour, global::EFT.Visual.IDress
  {
    [SerializeField]
    private global::EFT.Visual.RetractableStockView.BonePosition[] _bonePositions;


    [Serializable]
    public struct BonePosition
    {
      public string BoneName;
      public Transform Bone;
      public Vector3 RetractedPosition;
      public Vector3 NormalPosition;
    }
  }
}
