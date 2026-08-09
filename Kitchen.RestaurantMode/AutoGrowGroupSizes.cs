using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000186 RID: 390
	public class AutoGrowGroupSizes : StartOfNightSystem
	{
		// Token: 0x06000501 RID: 1281 RVA: 0x00016BF8 File Offset: 0x00014DF8
		protected override void OnUpdate()
		{
			SKitchenParameters skitchenParameters;
			if (!base.Require<SKitchenParameters>(out skitchenParameters))
			{
				return;
			}
			int day = base.GetOrDefault<SDay>().Day;
			if (base.HasStatus(RestaurantStatus.AutumnGroupSizesGroup) && ((day <= ProgressionHelpers.FinalDay && day % 3 == 0) || (day > ProgressionHelpers.FinalDay && (day - ProgressionHelpers.FinalDay) % 10 == 0)))
			{
				skitchenParameters.Parameters.MinimumGroupSize = skitchenParameters.Parameters.MinimumGroupSize + 1;
				skitchenParameters.Parameters.MaximumGroupSize = skitchenParameters.Parameters.MaximumGroupSize + 1;
				base.Set<SKitchenParameters>(skitchenParameters);
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
