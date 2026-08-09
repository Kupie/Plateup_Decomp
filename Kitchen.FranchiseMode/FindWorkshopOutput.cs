using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200017D RID: 381
	public class FindWorkshopOutput : FranchiseSystem
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x00018F54 File Offset: 0x00017154
		protected override void Initialise()
		{
			base.Initialise();
			this.Inputs = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CWorkshopInput),
				typeof(CItemHolder)
			});
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00018FA8 File Offset: 0x000171A8
		protected override void OnUpdate()
		{
			if (this.Inputs.IsEmpty)
			{
				return;
			}
			SWorkshopOutput sworkshopOutput;
			if (!base.Require<SWorkshopOutput>(out sworkshopOutput))
			{
				return;
			}
			if (this.Recipes == null)
			{
				this.Recipes = base.Data.Get<WorkshopRecipe>();
			}
			using (NativeArray<CItemHolder> nativeArray = this.Inputs.ToComponentDataArray<CItemHolder>(Allocator.Temp))
			{
				this.InputAppliances.Clear();
				int num = 0;
				foreach (CItemHolder citemHolder in nativeArray)
				{
					CCrateAppliance ccrateAppliance;
					Appliance appliance;
					if (base.Require<CCrateAppliance>(citemHolder, out ccrateAppliance) && base.Data.TryGet<Appliance>(ccrateAppliance.Appliance, out appliance, true))
					{
						this.InputAppliances.Add(appliance);
						num += appliance.ID;
					}
				}
				if (num != this.CachedIDSum)
				{
					this.CachedIDSum = num;
					base.Set<SWorkshopOutput>(new SWorkshopOutput
					{
						Nonce = sworkshopOutput.Nonce
					});
					if (!this.InputAppliances.IsNullOrEmpty<Appliance>())
					{
						using (IEnumerator<WorkshopRecipe> enumerator2 = this.Recipes.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Appliance appliance2;
								if (enumerator2.Current.IsSatisfied(this.InputAppliances, out appliance2))
								{
									base.Set<SWorkshopOutput>(new SWorkshopOutput
									{
										Nonce = sworkshopOutput.Nonce,
										OutputAppliance = appliance2.ID,
										IsReady = true
									});
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400042F RID: 1071
		private EntityQuery Inputs;

		// Token: 0x04000430 RID: 1072
		private List<Appliance> InputAppliances = new List<Appliance>();

		// Token: 0x04000431 RID: 1073
		private IEnumerable<WorkshopRecipe> Recipes;

		// Token: 0x04000432 RID: 1074
		private int CachedIDSum;
	}
}
