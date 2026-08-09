using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000067 RID: 103
	public class CreateItemReturns : FranchiseSystem
	{
		// Token: 0x06000136 RID: 310 RVA: 0x000078E0 File Offset: 0x00005AE0
		protected override void Initialise()
		{
			base.Initialise();
			this.ItemReturns = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CReturnItem),
				typeof(CHeldBy)
			});
			base.RequireForUpdate(this.ItemReturns);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007940 File Offset: 0x00005B40
		protected override void OnUpdate()
		{
			Vector3 vector = new Vector3(-1f, 0f, -5f);
			bool flag = false;
			for (int i = 0; i < 5; i++)
			{
				if (base.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity))
				{
					flag = true;
					break;
				}
				vector.x += 1f;
			}
			if (!flag)
			{
				return;
			}
			Entity entity = this.ItemReturns.First();
			if (base.HasComponent<CHeldAppliance>(entity))
			{
				base.EntityManager.RemoveComponent<CHeldAppliance>(entity);
				base.EntityManager.RemoveComponent<CHeldBy>(entity);
				base.EntityManager.AddComponent<CRemoveView>(entity);
				base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.Appliance
				});
				base.EntityManager.SetComponentData<CPosition>(entity, vector);
				base.TileManager.SetOccupant(vector, entity, OccupancyLayer.Default);
			}
			else
			{
				Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CCreateAppliance),
					typeof(CPosition),
					typeof(CItemHolder),
					typeof(CMaintainInView)
				});
				base.EntityManager.SetComponentData<CCreateAppliance>(entity2, new CCreateAppliance
				{
					ID = AssetReference.ItemReturnAppliance
				});
				base.EntityManager.SetComponentData<CPosition>(entity2, new CPosition(vector));
				base.EntityManager.SetComponentData<CItemHolder>(entity2, new CItemHolder
				{
					HeldItem = entity
				});
				base.EntityManager.SetComponentData<CHeldBy>(entity, new CHeldBy
				{
					Holder = entity2
				});
			}
			base.EntityManager.RemoveComponent<CReturnItem>(entity);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400010A RID: 266
		private EntityQuery ItemReturns;
	}
}
