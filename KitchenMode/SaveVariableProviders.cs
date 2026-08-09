using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000284 RID: 644
	public class SaveVariableProviders : GameSystemBase
	{
		// Token: 0x06000706 RID: 1798 RVA: 0x0001D078 File Offset: 0x0001B278
		protected override void Initialise()
		{
			base.Initialise();
			this.ProviderEntities = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CVariableProvider),
				typeof(CPosition),
				typeof(CItemProvider)
			});
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001D0E0 File Offset: 0x0001B2E0
		protected override void OnUpdate()
		{
			if (!base.Has<SPracticeMode>())
			{
				return;
			}
			using (NativeArray<CVariableProvider> nativeArray = this.ProviderEntities.ToComponentDataArray<CVariableProvider>(Allocator.Temp))
			{
				using (NativeArray<CPosition> nativeArray2 = this.ProviderEntities.ToComponentDataArray<CPosition>(Allocator.Temp))
				{
					SaveVariableProviders.Providers.Clear();
					SaveVariableProviders.ProviderPositions.Clear();
					foreach (CVariableProvider cvariableProvider in nativeArray)
					{
						SaveVariableProviders.Providers.Add(cvariableProvider);
					}
					foreach (CPosition cposition in nativeArray2)
					{
						SaveVariableProviders.ProviderPositions.Add(cposition);
					}
				}
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001D1E4 File Offset: 0x0001B3E4
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			if (SaveVariableProviders.Providers == null || SaveVariableProviders.ProviderPositions == null)
			{
				return;
			}
			NativeArray<Entity> nativeArray = this.ProviderEntities.ToEntityArray(Allocator.Temp);
			NativeArray<CVariableProvider> nativeArray2 = this.ProviderEntities.ToComponentDataArray<CVariableProvider>(Allocator.Temp);
			NativeArray<CItemProvider> nativeArray3 = this.ProviderEntities.ToComponentDataArray<CItemProvider>(Allocator.Temp);
			NativeArray<CPosition> nativeArray4 = this.ProviderEntities.ToComponentDataArray<CPosition>(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				for (int j = 0; j < SaveVariableProviders.Providers.Count; j++)
				{
					if ((nativeArray4[i].Position - SaveVariableProviders.ProviderPositions[j].Position).Chebyshev() < 0.1f)
					{
						CVariableProvider cvariableProvider = nativeArray2[i];
						cvariableProvider.Current = SaveVariableProviders.Providers[j].Current;
						base.SetComponent<CVariableProvider>(nativeArray[i], cvariableProvider);
						CItemProvider citemProvider = nativeArray3[j];
						citemProvider.SetAsItem(cvariableProvider.Provide);
						base.SetComponent<CItemProvider>(nativeArray[i], citemProvider);
						break;
					}
				}
			}
			SaveVariableProviders.Providers.Clear();
			SaveVariableProviders.ProviderPositions.Clear();
			nativeArray.Dispose();
			nativeArray2.Dispose();
			nativeArray4.Dispose();
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000639 RID: 1593
		private EntityQuery ProviderEntities;

		// Token: 0x0400063A RID: 1594
		private static List<CVariableProvider> Providers = new List<CVariableProvider>();

		// Token: 0x0400063B RID: 1595
		private static List<CPosition> ProviderPositions = new List<CPosition>();
	}
}
