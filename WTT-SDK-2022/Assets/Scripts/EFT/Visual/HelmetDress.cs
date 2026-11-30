using UnityEngine;

namespace EFT.Visual
{
    public class HelmetDress : MonoBehaviour, global::EFT.Visual.IDress, global::EFT.IAddHandler, global::EFT.IItemRelatedView, global::EFT.IRemoveHandler
    {

        public Quaternion OffRotation;

        public Quaternion OnRotation;

        public Transform HingeTransform;

        public HysteresisFilter Filter;

    }
}