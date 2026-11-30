public class BodyPartCollider : global::EFT.Ballistics.BallisticCollider
{
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float penetrationDamageMod;
	public global::EBodyPart BodyPartType;
	public global::EBodyPartColliderType BodyPartColliderType;
	public global::UnityEngine.Collider Collider;
	public string PlayerProfileID;
	public global::UnityEngine.Transform ColliderTransformCached;
	public global::UnityEngine.Transform TransformCached;
}
