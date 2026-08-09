using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000554 RID: 1364
	public class PruneSeed : GenericSystemBase
	{
		// Token: 0x06000F9E RID: 3998 RVA: 0x000427A8 File Offset: 0x000409A8
		protected override void OnUpdate()
		{
			PruneSeed.<>c__DisplayClass1_0 CS$<>8__locals1 = default(PruneSeed.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00042888 File Offset: 0x00040A88
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneSeed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x000428C0 File Offset: 0x00040AC0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDisplayDuration>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<PruneSeed.CPruneSeedAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000EDB RID: 3803
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000EDC RID: 3804
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000555 RID: 1365
		public struct CPruneSeedAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}

		// Token: 0x02000557 RID: 1367
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000FA4 RID: 4004 RVA: 0x00042968 File Offset: 0x00040B68
			internal void OriginalLambdaBody(Entity nursery_entity, ref CDisplayDuration display, in CTakesDuration duration, in CItemHolder holder, in PruneSeed.CPruneSeedAfterDuration nursery)
			{
				CSeedling cseedling;
				if (!this.<>4__this.Require<CSeedling>(holder.HeldItem, out cseedling) || cseedling.Stage <= 0)
				{
					display.ShowWhenEmpty = false;
					return;
				}
				display.ShowWhenEmpty = true;
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				cseedling.Stage--;
				this.ctx.Set<CSeedling>(holder.HeldItem, cseedling);
			}

			// Token: 0x06000FA5 RID: 4005 RVA: 0x000429D8 File Offset: 0x00040BD8
			public void ReadFromDisplayClass(ref PruneSeed.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000FA6 RID: 4006 RVA: 0x000429F2 File Offset: 0x00040BF2
			public void WriteToDisplayClass(ref PruneSeed.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000FA7 RID: 4007 RVA: 0x00042A0C File Offset: 0x00040C0C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000FA8 RID: 4008 RVA: 0x00042A50 File Offset: 0x00040C50
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_nursery_entity.For(i);
					ref CDisplayDuration ptr = ref runtimes.runtime_display.For(i);
					ref CTakesDuration ptr2 = ref runtimes.runtime_duration.For(i);
					ref CItemHolder ptr3 = ref runtimes.runtime_holder.For(i);
					PruneSeed.CPruneSeedAfterDuration cpruneSeedAfterDuration = runtimes.runtime_nursery.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in cpruneSeedAfterDuration);
				}
			}

			// Token: 0x06000FA9 RID: 4009 RVA: 0x00042AE9 File Offset: 0x00040CE9
			public void ScheduleTimeInitialize(PruneSeed componentSystem, ref PruneSeed.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000FAA RID: 4010 RVA: 0x00042B04 File Offset: 0x00040D04
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000EDF RID: 3807
			public PruneSeed <>4__this;

			// Token: 0x04000EE0 RID: 3808
			public EntityContext ctx;

			// Token: 0x04000EE1 RID: 3809
			private PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000EE2 RID: 3810
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000EE3 RID: 3811
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000558 RID: 1368
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000FAB RID: 4011 RVA: 0x00042B28 File Offset: 0x00040D28
				public void ScheduleTimeInitialize(PruneSeed componentSystem)
				{
					this.forParameter_nursery_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_display.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_nursery.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000FAC RID: 4012 RVA: 0x00042B78 File Offset: 0x00040D78
				public PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_nursery_entity = this.forParameter_nursery_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_display = this.forParameter_display.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_nursery = this.forParameter_nursery.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000EE4 RID: 3812
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_nursery_entity;

				// Token: 0x04000EE5 RID: 3813
				private LambdaParameterValueProvider_IComponentData<CDisplayDuration> forParameter_display;

				// Token: 0x04000EE6 RID: 3814
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000EE7 RID: 3815
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000EE8 RID: 3816
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<PruneSeed.CPruneSeedAfterDuration> forParameter_nursery;

				// Token: 0x02000559 RID: 1369
				public struct Runtimes
				{
					// Token: 0x04000EE9 RID: 3817
					public LambdaParameterValueProvider_Entity.Runtime runtime_nursery_entity;

					// Token: 0x04000EEA RID: 3818
					public LambdaParameterValueProvider_IComponentData<CDisplayDuration>.Runtime runtime_display;

					// Token: 0x04000EEB RID: 3819
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000EEC RID: 3820
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000EED RID: 3821
					public LambdaParameterValueProvider_IComponentData_Tag<PruneSeed.CPruneSeedAfterDuration>.Runtime runtime_nursery;
				}
			}
		}
	}
}
