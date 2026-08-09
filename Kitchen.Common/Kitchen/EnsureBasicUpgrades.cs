using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200046D RID: 1133
	public class EnsureBasicUpgrades : GenericSystemBase
	{
		// Token: 0x06000C69 RID: 3177 RVA: 0x000384FA File Offset: 0x000366FA
		protected override void Initialise()
		{
			this.Upgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgrade) });
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00038524 File Offset: 0x00036724
		protected override void OnUpdate()
		{
			NativeArray<CUpgrade> nativeArray = this.Upgrades.ToComponentDataArray<CUpgrade>(Allocator.Temp);
			foreach (int num in this.BasicUpgrades)
			{
				this.EnsureUpgrade(num, nativeArray);
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003858C File Offset: 0x0003678C
		protected void EnsureUpgrade(int new_id, NativeArray<CUpgrade> existing)
		{
			using (NativeArray<CUpgrade>.Enumerator enumerator = existing.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ID == new_id)
					{
						return;
					}
				}
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CUpgrade),
				typeof(CPersistThroughSceneChanges)
			});
			base.EntityManager.AddComponentData<CUpgrade>(entity, new CUpgrade
			{
				ID = new_id
			});
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000BC2 RID: 3010
		private EntityQuery Upgrades;

		// Token: 0x04000BC3 RID: 3011
		private List<int> BasicUpgrades = new List<int>
		{
			AssetReference.DishSteak,
			AssetReference.LayoutBasic,
			AssetReference.DefaultSetting
		};
	}
}
