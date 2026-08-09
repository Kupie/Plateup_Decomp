using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000235 RID: 565
	public class AutomaticBookingDesks : GameSystemBase
	{
		// Token: 0x060006CF RID: 1743 RVA: 0x00021D00 File Offset: 0x0001FF00
		protected override void OnUpdate()
		{
			AutomaticBookingDesks.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AutomaticBookingDesks.<>c__DisplayClass0_0);
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickAutoBookingDesk))
			{
				return;
			}
			CS$<>8__locals1.is_day = base.Has<SIsDayTime>();
			ForEachLambdaJobDescription entities = base.Entities;
			AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00021DBC File Offset: 0x0001FFBC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AutomaticBookingDesks.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00021DF4 File Offset: 0x0001FFF4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CAccelerateTimeAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000565 RID: 1381
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000566 RID: 1382
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000237 RID: 567
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006D5 RID: 1749 RVA: 0x00021E67 File Offset: 0x00020067
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CAccelerateTimeAfterDuration skip)
			{
				duration.Manual = !this.is_day;
				duration.Total = 15f;
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x00021E83 File Offset: 0x00020083
			public void ReadFromDisplayClass(ref AutomaticBookingDesks.<>c__DisplayClass0_0 displayClass)
			{
				this.is_day = displayClass.is_day;
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x00021E91 File Offset: 0x00020091
			public void WriteToDisplayClass(ref AutomaticBookingDesks.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.is_day = this.is_day;
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x00021EA0 File Offset: 0x000200A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x00021EE4 File Offset: 0x000200E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					CAccelerateTimeAfterDuration caccelerateTimeAfterDuration = runtimes.runtime_skip.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in caccelerateTimeAfterDuration);
				}
			}

			// Token: 0x060006DA RID: 1754 RVA: 0x00021F5F File Offset: 0x0002015F
			public void ScheduleTimeInitialize(AutomaticBookingDesks componentSystem, ref AutomaticBookingDesks.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006DB RID: 1755 RVA: 0x00021F78 File Offset: 0x00020178
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000568 RID: 1384
			public bool is_day;

			// Token: 0x04000569 RID: 1385
			private AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400056A RID: 1386
			[NativeDisableUnsafePtrRestriction]
			private unsafe AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400056B RID: 1387
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000238 RID: 568
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006DC RID: 1756 RVA: 0x00021F99 File Offset: 0x00020199
				public void ScheduleTimeInitialize(AutomaticBookingDesks componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_skip.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006DD RID: 1757 RVA: 0x00021FC4 File Offset: 0x000201C4
				public AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AutomaticBookingDesks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_skip = this.forParameter_skip.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400056C RID: 1388
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400056D RID: 1389
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400056E RID: 1390
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CAccelerateTimeAfterDuration> forParameter_skip;

				// Token: 0x02000239 RID: 569
				public struct Runtimes
				{
					// Token: 0x0400056F RID: 1391
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000570 RID: 1392
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000571 RID: 1393
					public LambdaParameterValueProvider_IComponentData_Tag<CAccelerateTimeAfterDuration>.Runtime runtime_skip;
				}
			}
		}
	}
}
