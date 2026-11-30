using UnityEngine;

namespace EFT.Game.Spawning
{
	[ExecuteInEditMode]
	public sealed class SpawnPointMarker : MonoBehaviour, global::EFT.Game.Spawning.ISpawnPointCollider, global::IPositionPoint
	{
		public Vector3 Position
		{
			get
			{
				return base.transform.position;
			}
		}

		public ISpawnPoint SpawnPoint
		{
			get
			{
				return this._spawnPoint;
			}
		}

		public void OnDrawGizmos()
		{
			if (BotConfigurationDataStore.SpawnCategoryMask == ESpawnCategoryMask.None)
			{
				return;
			}
			bool flag = (this._spawnPoint.Categories & BotConfigurationDataStore.SpawnCategoryMask) != ESpawnCategoryMask.None;
			EPlayerSideMask eplayerSideMask = this._spawnPoint.Sides & BotConfigurationDataStore.PlayerSideMask;
			if (flag && eplayerSideMask != EPlayerSideMask.None)
			{
				this.DrawTall();
			}
		}

		public void OnDrawGizmosSelected()
		{
			if (BotConfigurationDataStore.SpawnCategoryMask == ESpawnCategoryMask.None)
			{
				this.DrawTall();
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 50f))
			{
				Gizmos.DrawLine(base.transform.position, raycastHit.point);
			}
			this.DrawCollider();
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawLine(Vector3.zero, Vector3.zero + Vector3.forward * 2f * 0.3f);
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.zero + (Vector3.forward * 1.5f * 0.3f + Vector3.left * 0.5f * 0.3f));
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.zero + (Vector3.forward * 1.5f * 0.3f + Vector3.right * 0.5f * 0.3f));
			Gizmos.color = this.Color;
			float d = 0.5f;
			Gizmos.DrawCube(Vector3.zero + Vector3.up * 2f, (Vector3.forward + Vector3.right) * d);
			Gizmos.DrawCube(Vector3.zero, (Vector3.forward + Vector3.right) * d);
			Vector3 a = (Vector3.forward + Vector3.right) * d * 0.5f;
			Vector3 a2 = (Vector3.forward + Vector3.left) * d * 0.5f;
			Vector3 a3 = (Vector3.back + Vector3.right) * d * 0.5f;
			Vector3 a4 = (Vector3.back + Vector3.left) * d * 0.5f;
			Vector3 b = Vector3.up * 2f;
			Vector3 b2 = Vector3.down * 0f;
			Gizmos.DrawLine(a + b, a + b2);
			Gizmos.DrawLine(a2 + b, a2 + b2);
			Gizmos.DrawLine(a3 + b, a3 + b2);
			Gizmos.DrawLine(a4 + b, a4 + b2);
		}

		private void DrawTall()
		{
			if (Application.isPlaying)
			{
				return;
			}
			switch (this.SpawnPoint.Sides)
			{
			case EPlayerSideMask.None:
				Gizmos.color = new Color(0f, 0f, 0f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Usec:
				Gizmos.color = new Color(0.2f, 0.4f, 0.9f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Bear:
				Gizmos.color = new Color(0.9f, 0.4f, 0.2f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Savage:
				Gizmos.color = new Color(0.4f, 0.9f, 0.2f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.All:
				goto IL_DD;
			}
			Gizmos.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
			IL_DD:
			GizmoUtils.DrawCube(base.transform.position + Vector3.up * 120f * 0.5f, base.transform.rotation, new Vector3(1f, 120f, 1f));
		}

		private void DrawCollider()
		{
			if (!(this._collider == null) && this._collider.enabled)
			{
				Collider collider = this._collider;
				if (collider != null)
				{
					if (collider is BoxCollider)
					{
						return;
					}
					SphereCollider sphereCollider;
					if ((sphereCollider = (collider as SphereCollider)) != null)
					{
						SphereCollider sphereCollider2 = sphereCollider;
						Gizmos.DrawWireSphere(this.SpawnPoint.Position + sphereCollider2.center, sphereCollider2.radius);
					}
				}
				return;
			}
		}

		public Color Color = global::UnityEngine.Color.green;

		[SerializeField]
		private SpawnPoint _spawnPoint;

		[SerializeField]
		private Collider _collider;

		bool EFT.Game.Spawning.ISpawnPointCollider.Contains(global::UnityEngine.Vector3 point)
		{
			return default;
		}

		public string DebugInfo()
		{
			return default;
		}
	}
}
