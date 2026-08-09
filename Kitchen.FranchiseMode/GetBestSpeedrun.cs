using System;
using Platforms;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000134 RID: 308
	public class GetBestSpeedrun : FranchiseFirstFrameSystem
	{
		// Token: 0x06000380 RID: 896 RVA: 0x00015150 File Offset: 0x00013350
		protected override async void OnUpdate()
		{
			EntityContext ctx = new EntityContext(base.EntityManager);
			if (SpeedrunHelpers.IsStatsRoomUnlocked(ctx))
			{
				if (Platform.Current.SupportsLeaderboards)
				{
					ValueTuple<SBestSpeedrun, bool> valueTuple = await SpeedrunHelpers.GetScore(ctx);
					SBestSpeedrun item = valueTuple.Item1;
					if (!valueTuple.Item2)
					{
						ctx.Destroy<SBestSpeedrun>();
					}
					else
					{
						try
						{
							Entity entity;
							if (!ctx.RequireEntity<SBestSpeedrun>(out entity))
							{
								entity = ctx.CreateEntity();
								ctx.Add<SBestSpeedrun>(entity);
							}
							ctx.Ensure<CPersistThroughSceneChanges>(entity, true);
							ctx.Set<SBestSpeedrun>(entity, item);
						}
						catch (ObjectDisposedException)
						{
						}
					}
				}
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
