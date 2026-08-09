using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000122 RID: 290
	public class CreateExpGrants : FranchiseFirstFrameSystem
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0001418C File Offset: 0x0001238C
		protected override void Initialise()
		{
			base.Initialise();
			this.Grants = base.GetEntityQuery(new ComponentType[] { typeof(CExpGrant) });
			this.HeatGrants = base.GetEntityQuery(new ComponentType[] { typeof(CHeatGrant) });
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000141F0 File Offset: 0x000123F0
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<CSceneFirstFrame>())
			{
				return;
			}
			this.Grants.ToEntityArray(Allocator.Temp);
			NativeArray<CExpGrant> nativeArray = this.Grants.ToComponentDataArray<CExpGrant>(Allocator.Temp);
			int num = 0;
			foreach (CExpGrant cexpGrant in nativeArray)
			{
				if (!cexpGrant.IsGranted)
				{
					num += cexpGrant.Amount;
				}
			}
			foreach (EntityData<CHeatGrant, NullType, NullType> entityData in EntityLookup.Create<CHeatGrant>(this.HeatGrants).Iterate())
			{
				Achievements.HasBeatenHeatLevel(entityData.Value1.Dish, entityData.Value1.HeatLevel);
			}
			if (Debug.isDebugBuild)
			{
				num += 1000;
			}
			if (num > 0)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CCreateAppliance),
					typeof(CPosition),
					typeof(CExpGrantAppliance)
				});
				base.EntityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
				{
					ID = AssetReference.ExpGranter
				});
				base.EntityManager.SetComponentData<CPosition>(entity, new CPosition
				{
					Position = new Vector3(4f, 0f, 6f)
				});
				base.EntityManager.SetComponentData<CExpGrantAppliance>(entity, new CExpGrantAppliance
				{
					Amount = num
				});
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040002FD RID: 765
		private EntityQuery Grants;

		// Token: 0x040002FE RID: 766
		private EntityQuery HeatGrants;
	}
}
