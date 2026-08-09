using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200055A RID: 1370
	public class TurnPlantToCompost : GenericSystemBase
	{
		// Token: 0x06000FAD RID: 4013 RVA: 0x00042BFC File Offset: 0x00040DFC
		protected override void OnUpdate()
		{
			TurnPlantToCompost.<>c__DisplayClass1_0 CS$<>8__locals1 = default(TurnPlantToCompost.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				SCompostLevel orDefault = base.GetOrDefault<SCompostLevel>();
				CS$<>8__locals1.gained = 0;
				ForEachLambdaJobDescription entities = base.Entities;
				TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				if (CS$<>8__locals1.gained != 0)
				{
					orDefault.Increase(CS$<>8__locals1.gained);
					CS$<>8__locals1.ctx.Ensure<SCompostLevel>(orDefault, true);
					base.Set<CRequestSave>(base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestSave) }), new CRequestSave
					{
						SaveType = SaveType.Auto
					});
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00042DA4 File Offset: 0x00040FA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TurnPlantToCompost.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00042DDC File Offset: 0x00040FDC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDisplayDuration>(),
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000EEE RID: 3822
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000EEF RID: 3823
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200055B RID: 1371
		public struct CTurnPlantToCompostAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}

		// Token: 0x0200055D RID: 1373
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000FB3 RID: 4019 RVA: 0x00042E84 File Offset: 0x00041084
			internal void OriginalLambdaBody(Entity nursery_entity, ref CDisplayDuration display, ref CItemHolder holder, in CTakesDuration duration, in TurnPlantToCompost.CTurnPlantToCompostAfterDuration nursery)
			{
				if (!this.<>4__this.Has<CPlant>(holder.HeldItem))
				{
					display.ShowWhenEmpty = false;
					return;
				}
				display.ShowWhenEmpty = true;
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				this.gained += GreenhouseHelpers.GainFromComposting;
				this.ctx.Destroy(holder.HeldItem);
				holder.HeldItem = default(Entity);
			}

			// Token: 0x06000FB4 RID: 4020 RVA: 0x00042EFA File Offset: 0x000410FA
			public void ReadFromDisplayClass(ref TurnPlantToCompost.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.gained = displayClass.gained;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000FB5 RID: 4021 RVA: 0x00042F20 File Offset: 0x00041120
			public void WriteToDisplayClass(ref TurnPlantToCompost.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.gained = this.gained;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000FB6 RID: 4022 RVA: 0x00042F48 File Offset: 0x00041148
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000FB7 RID: 4023 RVA: 0x00042F8C File Offset: 0x0004118C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_nursery_entity.For(i);
					ref CDisplayDuration ptr = ref runtimes.runtime_display.For(i);
					ref CItemHolder ptr2 = ref runtimes.runtime_holder.For(i);
					ref CTakesDuration ptr3 = ref runtimes.runtime_duration.For(i);
					TurnPlantToCompost.CTurnPlantToCompostAfterDuration cturnPlantToCompostAfterDuration = runtimes.runtime_nursery.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref ptr2, in ptr3, in cturnPlantToCompostAfterDuration);
				}
			}

			// Token: 0x06000FB8 RID: 4024 RVA: 0x00043025 File Offset: 0x00041225
			public void ScheduleTimeInitialize(TurnPlantToCompost componentSystem, ref TurnPlantToCompost.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000FB9 RID: 4025 RVA: 0x00043040 File Offset: 0x00041240
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000EF3 RID: 3827
			public TurnPlantToCompost <>4__this;

			// Token: 0x04000EF4 RID: 3828
			public int gained;

			// Token: 0x04000EF5 RID: 3829
			public EntityContext ctx;

			// Token: 0x04000EF6 RID: 3830
			private TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000EF7 RID: 3831
			[NativeDisableUnsafePtrRestriction]
			private unsafe TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000EF8 RID: 3832
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200055E RID: 1374
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000FBA RID: 4026 RVA: 0x00043064 File Offset: 0x00041264
				public void ScheduleTimeInitialize(TurnPlantToCompost componentSystem)
				{
					this.forParameter_nursery_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_display.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_nursery.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000FBB RID: 4027 RVA: 0x000430B4 File Offset: 0x000412B4
				public TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TurnPlantToCompost.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_nursery_entity = this.forParameter_nursery_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_display = this.forParameter_display.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_nursery = this.forParameter_nursery.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000EF9 RID: 3833
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_nursery_entity;

				// Token: 0x04000EFA RID: 3834
				private LambdaParameterValueProvider_IComponentData<CDisplayDuration> forParameter_display;

				// Token: 0x04000EFB RID: 3835
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000EFC RID: 3836
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000EFD RID: 3837
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<TurnPlantToCompost.CTurnPlantToCompostAfterDuration> forParameter_nursery;

				// Token: 0x0200055F RID: 1375
				public struct Runtimes
				{
					// Token: 0x04000EFE RID: 3838
					public LambdaParameterValueProvider_Entity.Runtime runtime_nursery_entity;

					// Token: 0x04000EFF RID: 3839
					public LambdaParameterValueProvider_IComponentData<CDisplayDuration>.Runtime runtime_display;

					// Token: 0x04000F00 RID: 3840
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000F01 RID: 3841
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000F02 RID: 3842
					public LambdaParameterValueProvider_IComponentData_Tag<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>.Runtime runtime_nursery;
				}
			}
		}
	}
}
