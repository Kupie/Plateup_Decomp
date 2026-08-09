using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001C RID: 28
	public class FixDuplicatedFranchises : FranchiseSystem
	{
		// Token: 0x06000045 RID: 69 RVA: 0x0000379C File Offset: 0x0000199C
		protected override void Initialise()
		{
			base.Initialise();
			this.Franchises = base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseItem) });
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000037CC File Offset: 0x000019CC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<FixDuplicatedFranchises.SHasRun>())
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.Franchises.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CFranchiseItem> nativeArray2 = this.Franchises.ToComponentDataArray<CFranchiseItem>(Allocator.Temp))
				{
					if (nativeArray.Length >= 2)
					{
						for (int i = nativeArray.Length - 1; i >= 0; i--)
						{
							for (int j = 0; j < i; j++)
							{
								if (this.AreEquivalent(nativeArray2[i], nativeArray2[j]))
								{
									base.EntityManager.DestroyEntity(nativeArray[i]);
								}
							}
						}
						base.Set<FixDuplicatedFranchises.SHasRun>(default(FixDuplicatedFranchises.SHasRun));
					}
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000038A4 File Offset: 0x00001AA4
		private bool AreEquivalent(CFranchiseItem f1, CFranchiseItem f2)
		{
			return !((in f1.Name) != (in f2.Name)) && f1.MapSeed.IntValue == f2.MapSeed.IntValue && f1.Cards.IsEquivalent(f2.Cards);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400004D RID: 77
		private EntityQuery Franchises;

		// Token: 0x0200001D RID: 29
		private struct SHasRun : IComponentData
		{
		}
	}
}
