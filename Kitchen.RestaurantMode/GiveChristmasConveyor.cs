using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FF RID: 511
	public class GiveChristmasConveyor : DaySystem
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x0001E460 File Offset: 0x0001C660
		protected override void OnUpdate()
		{
			if (base.HasStatus(RestaurantStatus.ChristmasConveyors))
			{
				Entity entity = base.GetEntity<GiveChristmasConveyor.CMarker>();
				base.Set<CGrantsExtraBlueprint>(entity, new CGrantsExtraBlueprint
				{
					ID = AssetReference.Belt,
					IsFree = false,
					CanBeDuplicated = true
				});
			}
			if (base.HasStatus(RestaurantStatus.ChristmasBuffets))
			{
				Entity entity2 = base.GetEntity<GiveChristmasConveyor.CMarker>();
				base.Set<CGrantsExtraBlueprint>(entity2, new CGrantsExtraBlueprint
				{
					ID = AssetReference.Buffet,
					IsFree = false,
					CanBeDuplicated = true
				});
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x02000200 RID: 512
		private struct CMarker : IComponentData
		{
		}
	}
}
