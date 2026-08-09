using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004AD RID: 1197
	[UpdateInGroup(typeof(InitializationSystemGroup))]
	public class UpdateTime : GenericSystemBase
	{
		// Token: 0x06000D70 RID: 3440 RVA: 0x0003B11C File Offset: 0x0003931C
		protected override void Initialise()
		{
			base.Initialise();
			EntityContext entityContext = new EntityContext(base.EntityManager);
			UpdateTime.EnsureGameTime(entityContext, false);
			this.EnsureGameTimePrecise(entityContext);
			this.PauseRequests = base.GetEntityQuery(new ComponentType[] { typeof(CGamePauseRequest) });
			this.PauseBlocks = base.GetEntityQuery(new ComponentType[] { typeof(CGamePauseBlock) });
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0003B19C File Offset: 0x0003939C
		protected override void OnUpdate()
		{
			EntityContext entityContext = new EntityContext(base.EntityManager);
			SGameTime sgameTime = UpdateTime.EnsureGameTime(entityContext, true);
			SGameTimePrecise sgameTimePrecise = this.EnsureGameTimePrecise(entityContext);
			float num = Mathf.Clamp(global::UnityEngine.Time.unscaledDeltaTime, 0f, 0.25f);
			bool flag = !this.PauseRequests.IsEmpty && this.PauseBlocks.IsEmpty;
			sgameTime.IsPaused = flag;
			global::UnityEngine.Time.timeScale = (float)(flag ? 0 : 1);
			if (!flag)
			{
				sgameTime.DeltaTime = num * sgameTime.GameSpeed;
				sgameTimePrecise.TotalTime += (double)sgameTime.DeltaTime;
				sgameTime.TotalTime = (float)sgameTimePrecise.TotalTime;
			}
			else
			{
				sgameTime.DeltaTime = 0f;
			}
			sgameTime.RealDeltaTime = num;
			sgameTime.RealTotalTime += sgameTime.RealDeltaTime;
			entityContext.Set<SGameTime>(sgameTime);
			entityContext.Set<SGameTimePrecise>(sgameTimePrecise);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0003B27C File Offset: 0x0003947C
		private static SGameTime EnsureGameTime(EntityContext ctx, bool warn_if_missing = false)
		{
			SGameTime sgameTime;
			if (ctx.Require<SGameTime>(out sgameTime))
			{
				return sgameTime;
			}
			if (warn_if_missing)
			{
				Debug.LogWarning("Had to recreate SGameTime, you may have loaded a corrupted save. Other things might not work");
			}
			Entity entity = ctx.CreateEntity();
			ctx.Add<CPersistThroughSceneChanges>(entity);
			sgameTime = SGameTime.New();
			ctx.Set<SGameTime>(entity, sgameTime);
			return sgameTime;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0003B2C4 File Offset: 0x000394C4
		private SGameTimePrecise EnsureGameTimePrecise(EntityContext ctx)
		{
			SGameTimePrecise sgameTimePrecise;
			if (ctx.Require<SGameTimePrecise>(out sgameTimePrecise))
			{
				return sgameTimePrecise;
			}
			Entity entity = ctx.CreateEntity();
			ctx.Add<CPersistThroughSceneChanges>(entity);
			sgameTimePrecise = default(SGameTimePrecise);
			SGameTime sgameTime;
			if (ctx.Require<SGameTime>(out sgameTime))
			{
				sgameTimePrecise.TotalTime = (double)sgameTime.TotalTime;
			}
			ctx.Set<SGameTimePrecise>(entity, sgameTimePrecise);
			return sgameTimePrecise;
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0003B31C File Offset: 0x0003951C
		public static void Reset(EntityContext ctx)
		{
			ctx.Set<SGameTime>(SGameTime.New());
			ctx.Set<SGameTimePrecise>(default(SGameTimePrecise));
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000C1D RID: 3101
		private EntityQuery PauseRequests;

		// Token: 0x04000C1E RID: 3102
		private EntityQuery PauseBlocks;
	}
}
