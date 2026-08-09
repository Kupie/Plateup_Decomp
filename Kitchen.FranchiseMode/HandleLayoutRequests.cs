using System;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000BC RID: 188
	public class HandleLayoutRequests : FranchiseSystem
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
		protected override void Initialise()
		{
			base.Initialise();
			this.LayoutUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CLayoutUpgrade) });
			this.LayoutSizeUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeExtraLayout) });
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(HandleLayoutRequests.SLayoutRequest) });
			this.Slots = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CreateLayoutSlots.CLayoutSlot),
				typeof(CItemHolder)
			});
			this.MapItems = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemLayoutMap),
				typeof(HandleLayoutRequests.CClearOnLayoutRequest)
			});
			this.SettingSelectors = base.GetEntityQuery(new ComponentType[] { typeof(CSettingSelector) });
			base.RequireForUpdate(this.Requests);
			base.RequireForUpdate(this.Slots);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000D4F7 File Offset: 0x0000B6F7
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000D4FE File Offset: 0x0000B6FE
		public static bool Initialised { get; private set; }

		// Token: 0x06000209 RID: 521 RVA: 0x0000D508 File Offset: 0x0000B708
		protected override void OnUpdate()
		{
			HandleLayoutRequests.SLayoutRequest slayoutRequest;
			if (!base.Require<HandleLayoutRequests.SLayoutRequest>(out slayoutRequest) || slayoutRequest.HasBeenCreated)
			{
				return;
			}
			base.EntityManager.DestroyEntity(this.MapItems);
			int num = CSettingSelector.IDFromQuery(this.SettingSelectors);
			using (NativeArray<CLayoutUpgrade> nativeArray = this.LayoutUpgrades.ToComponentDataArray<CLayoutUpgrade>(Allocator.Temp))
			{
				int[] array = nativeArray.Select((CLayoutUpgrade x) => x.LayoutID).ToArray<int>();
				using (NativeArray<Entity> nativeArray2 = this.Slots.ToEntityArray(Allocator.Temp))
				{
					foreach (Entity entity in nativeArray2)
					{
						int num2 = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
						LayoutSeed ls = new LayoutSeed(num2, array);
						if (array.Length > 1)
						{
							array = array.Where((int x) => x != ls.LayoutID).ToArray<int>();
						}
						Entity entity2 = ls.GenerateMap(base.EntityManager, num);
						base.EntityManager.AddComponent<HandleLayoutRequests.CClearOnLayoutRequest>(entity2);
						base.EntityManager.SetComponentData<CItemHolder>(entity, entity2);
						base.EntityManager.SetComponentData<CHeldBy>(entity2, entity);
						base.EntityManager.SetComponentData<CHome>(entity2, entity);
					}
					slayoutRequest.HasBeenCreated = true;
					base.Set<HandleLayoutRequests.SLayoutRequest>(slayoutRequest);
					HandleLayoutRequests.Initialised = true;
				}
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001D1 RID: 465
		private EntityQuery LayoutUpgrades;

		// Token: 0x040001D2 RID: 466
		private EntityQuery LayoutSizeUpgrades;

		// Token: 0x040001D3 RID: 467
		private EntityQuery Requests;

		// Token: 0x040001D4 RID: 468
		private EntityQuery Slots;

		// Token: 0x040001D5 RID: 469
		private EntityQuery MapItems;

		// Token: 0x040001D6 RID: 470
		private EntityQuery SettingSelectors;

		// Token: 0x020000BD RID: 189
		private struct CClearOnLayoutRequest : IComponentData
		{
		}

		// Token: 0x020000BE RID: 190
		public struct SLayoutRequest : IComponentData
		{
			// Token: 0x040001D8 RID: 472
			public Entity Franchise;

			// Token: 0x040001D9 RID: 473
			public bool HasBeenCreated;
		}
	}
}
