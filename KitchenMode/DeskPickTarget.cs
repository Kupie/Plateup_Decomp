using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000237 RID: 567
	public class DeskPickTarget : GameSystemBase
	{
		// Token: 0x06000603 RID: 1539 RVA: 0x00019370 File Offset: 0x00017570
		protected override void OnUpdate()
		{
			DeskPickTarget.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DeskPickTarget.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.time = base.Time.TotalTime;
			ForEachLambdaJobDescription entities = base.Entities;
			DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00019428 File Offset: 0x00017628
		private bool MeetsConditions(Entity ent, CDeskTarget conditions, bool needs_enchant = false)
		{
			CBlueprintStore cblueprintStore;
			if (!base.Require<CBlueprintStore>(ent, out cblueprintStore))
			{
				return false;
			}
			if (!cblueprintStore.InUse)
			{
				return false;
			}
			if (needs_enchant)
			{
				if (cblueprintStore.HasBeenUpgraded)
				{
					return false;
				}
				Appliance appliance;
				if (!base.Data.TryGet<Appliance>(cblueprintStore.ApplianceID, out appliance, false))
				{
					return false;
				}
				if (!appliance.HasEnchantments)
				{
					return false;
				}
			}
			if (conditions.RequireMakeFree)
			{
				if (cblueprintStore.Price <= 1)
				{
					return false;
				}
				if (cblueprintStore.HasBeenMadeFree)
				{
					return false;
				}
			}
			if (conditions.RequireCopyable)
			{
				if (cblueprintStore.HasBeenCopied)
				{
					return false;
				}
				if (base.Has<CBlueprintStoreOriginalIsCopy>(ent))
				{
					return false;
				}
			}
			if (conditions.RequireUpgrade)
			{
				if (cblueprintStore.HasBeenUpgraded)
				{
					return false;
				}
				Appliance appliance2;
				if (!base.Data.TryGet<Appliance>(cblueprintStore.ApplianceID, out appliance2, false))
				{
					return false;
				}
				if (!appliance2.HasUpgrades)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000194EA File Offset: 0x000176EA
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeskPickTarget.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00019520 File Offset: 0x00017720
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDeskTarget>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000541 RID: 1345
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000542 RID: 1346
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000239 RID: 569
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600060A RID: 1546 RVA: 0x000195A8 File Offset: 0x000177A8
			internal void OriginalLambdaBody(Entity e, ref CDeskTarget target, in CPosition pos)
			{
				bool flag = this.<>4__this.Has<CDeskRequiresEnchantment>(e);
				if (target.NextTarget < this.time)
				{
					target.Target = default(Entity);
					target.NextTarget = this.time + target.RetargetTime;
					int num = global::UnityEngine.Random.Range(0, LayoutHelpers.AllNearby.Count);
					int room = this.<>4__this.TileManager.GetRoom(pos);
					for (int i = 0; i < LayoutHelpers.AllNearby.Count; i++)
					{
						LayoutPosition layoutPosition = LayoutHelpers.AllNearby[(i + num) % LayoutHelpers.AllNearby.Count];
						Entity occupant = this.<>4__this.TileManager.GetOccupant(pos.Position + layoutPosition, OccupancyLayer.Default);
						int room2 = this.<>4__this.TileManager.GetRoom(pos.Position + layoutPosition);
						if (room == room2 && this.<>4__this.MeetsConditions(occupant, target, flag))
						{
							target.Target = occupant;
							return;
						}
					}
				}
			}

			// Token: 0x0600060B RID: 1547 RVA: 0x000196CB File Offset: 0x000178CB
			public void ReadFromDisplayClass(ref DeskPickTarget.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.time = displayClass.time;
			}

			// Token: 0x0600060C RID: 1548 RVA: 0x000196E5 File Offset: 0x000178E5
			public void WriteToDisplayClass(ref DeskPickTarget.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.time = this.time;
			}

			// Token: 0x0600060D RID: 1549 RVA: 0x00019700 File Offset: 0x00017900
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x00019744 File Offset: 0x00017944
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_target.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x0600060F RID: 1551 RVA: 0x000197B7 File Offset: 0x000179B7
			public void ScheduleTimeInitialize(DeskPickTarget componentSystem, ref DeskPickTarget.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x000197D0 File Offset: 0x000179D0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000545 RID: 1349
			public DeskPickTarget <>4__this;

			// Token: 0x04000546 RID: 1350
			public float time;

			// Token: 0x04000547 RID: 1351
			private DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000548 RID: 1352
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000549 RID: 1353
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200023A RID: 570
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000611 RID: 1553 RVA: 0x000197F1 File Offset: 0x000179F1
				public void ScheduleTimeInitialize(DeskPickTarget componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_target.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000612 RID: 1554 RVA: 0x0001981C File Offset: 0x00017A1C
				public DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeskPickTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400054A RID: 1354
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400054B RID: 1355
				private LambdaParameterValueProvider_IComponentData<CDeskTarget> forParameter_target;

				// Token: 0x0400054C RID: 1356
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200023B RID: 571
				public struct Runtimes
				{
					// Token: 0x0400054D RID: 1357
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400054E RID: 1358
					public LambdaParameterValueProvider_IComponentData<CDeskTarget>.Runtime runtime_target;

					// Token: 0x0400054F RID: 1359
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
