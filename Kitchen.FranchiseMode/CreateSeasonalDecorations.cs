using System;
using System.Collections.Generic;
using KitchenData;

namespace Kitchen
{
	// Token: 0x0200011F RID: 287
	public class CreateSeasonalDecorations : FranchiseFirstFrameSystem
	{
		// Token: 0x06000343 RID: 835 RVA: 0x00013E14 File Offset: 0x00012014
		protected override void OnUpdate()
		{
			IEnumerable<SeasonalDecorationLayout> enumerable = GameData.Main.Get<SeasonalDecorationLayout>();
			Season season = Seasons.GetSeason();
			foreach (SeasonalDecorationLayout seasonalDecorationLayout in enumerable)
			{
				if (seasonalDecorationLayout.SeasonActive == season)
				{
					foreach (SeasonalDecorationLayout.Decoration decoration in seasonalDecorationLayout.Decorations)
					{
						this.Create(decoration.Appliance, decoration.Position, decoration.Facing);
					}
					foreach (SeasonalDecorationLayout.DecorOverride decorOverride in seasonalDecorationLayout.DecorOverrides)
					{
						base.Set<CChangeDecorEvent>(base.EntityManager.CreateEntity(), new CChangeDecorEvent
						{
							RoomID = decorOverride.RoomID,
							DecorID = decorOverride.Decor.ID,
							Type = decorOverride.Decor.Type
						});
					}
				}
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
