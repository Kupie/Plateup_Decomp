using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200006A RID: 106
	public class ExpandBoundsAtNight : RestaurantSystem
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00007C6B File Offset: 0x00005E6B
		protected override void Initialise()
		{
			base.Initialise();
			this.BoundPoints = base.GetEntityQuery(new ComponentType[] { typeof(ExpandBoundsAtNight.CNightBound) });
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007C9C File Offset: 0x00005E9C
		protected override void OnUpdate()
		{
			if (this.BoundPoints.IsEmpty)
			{
				Bounds bounds = base.Bounds;
				bounds.Expand(3f);
				this.CreateBoundPoint(new Vector3(bounds.min.x - 1f, 0f, bounds.min.z - 2f));
				this.CreateBoundPoint(new Vector3(bounds.min.x - 1f, 0f, bounds.max.z));
				this.CreateBoundPoint(new Vector3(bounds.max.x + 1f, 0f, bounds.min.z - 2f));
				this.CreateBoundPoint(new Vector3(bounds.max.x + 1f, 0f, bounds.max.z));
			}
			if (base.Has<SIsDayTime>())
			{
				base.EntityManager.RemoveComponent<CMaintainInView>(this.BoundPoints);
				return;
			}
			base.EntityManager.AddComponent<CMaintainInView>(this.BoundPoints);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007DC4 File Offset: 0x00005FC4
		private void CreateBoundPoint(Vector3 location)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(ExpandBoundsAtNight.CNightBound)
			});
			entityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Marker
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000F2 RID: 242
		private EntityQuery BoundPoints;

		// Token: 0x0200006B RID: 107
		private struct CNightBound : IComponentData
		{
		}
	}
}
