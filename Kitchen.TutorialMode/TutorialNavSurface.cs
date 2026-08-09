using System;
using UnityEngine;
using UnityEngine.AI;

namespace Kitchen
{
	// Token: 0x02000019 RID: 25
	public class TutorialNavSurface : MonoBehaviour
	{
		// Token: 0x06000055 RID: 85 RVA: 0x000036C3 File Offset: 0x000018C3
		public void Start()
		{
			this.Build();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000036CC File Offset: 0x000018CC
		public void Build()
		{
			this.Surface.collectObjects = CollectObjects.Children;
			this.Surface.layerMask = LayerMask.GetMask(new string[] { "Statics", "NavMesh Level Geometry" });
			this.Surface.tileSize = 32;
			this.Surface.overrideTileSize = true;
			this.Surface.voxelSize = 0.075f;
			this.Surface.overrideVoxelSize = true;
			this.Surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
			BoxCollider boxCollider = this.Surface.gameObject.GetComponent<BoxCollider>();
			if (boxCollider == null)
			{
				boxCollider = this.Surface.gameObject.AddComponent<BoxCollider>();
			}
			boxCollider.center = new Vector3(0f, 0f, 0f);
			boxCollider.size = new Vector3(70f, 0.01f, 10f);
			this.Surface.gameObject.SetLayer(LayerMask.NameToLayer("NavMesh Level Geometry"));
			this.Surface.BuildNavMesh();
		}

		// Token: 0x04000036 RID: 54
		public NavMeshSurface Surface;
	}
}
