using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200011E RID: 286
	public class CreateItemReturns : RestaurantSystem
	{
		// Token: 0x060003CE RID: 974 RVA: 0x00010B3C File Offset: 0x0000ED3C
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

		// Token: 0x060003CF RID: 975 RVA: 0x00010B9C File Offset: 0x0000ED9C
		protected override void OnUpdate()
		{
			Vector3 min = base.Bounds.min;
			Vector3 vector = min;
			vector.y = 0f;
			vector.z -= 2f;
			bool flag = false;
			int num = 0;
			while ((float)num < base.Bounds.size.z + 2f)
			{
				int num2 = 0;
				while ((float)num2 <= base.Bounds.size.x)
				{
					if (base.TileManager.IsSuitableEmptyTile(vector, false, true, false))
					{
						flag = true;
						break;
					}
					vector.x += 1f;
					num2++;
				}
				if (flag)
				{
					break;
				}
				vector.x = min.x;
				vector.z += 1f;
				num++;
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

		// Token: 0x060003D1 RID: 977 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040002AF RID: 687
		private EntityQuery ItemReturns;
	}
}
