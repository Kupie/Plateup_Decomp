using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200053B RID: 1339
	public class AddCompostToSeed : GenericSystemBase
	{
		// Token: 0x06000F52 RID: 3922 RVA: 0x000414C0 File Offset: 0x0003F6C0
		protected override void OnUpdate()
		{
			AddCompostToSeed.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AddCompostToSeed.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				SCompostLevel orDefault = base.GetOrDefault<SCompostLevel>();
				CS$<>8__locals1.can_compost = orDefault.Compost >= GreenhouseHelpers.PerComposting;
				CS$<>8__locals1.spent = 0;
				ForEachLambdaJobDescription entities = base.Entities;
				AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				if (CS$<>8__locals1.spent != 0)
				{
					orDefault.Increase(-CS$<>8__locals1.spent);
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

		// Token: 0x06000F54 RID: 3924 RVA: 0x00041688 File Offset: 0x0003F888
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AddCompostToSeed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000416C0 File Offset: 0x0003F8C0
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
				ComponentType.ReadOnly<AddCompostToSeed.CAddCompostAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000E92 RID: 3730
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E93 RID: 3731
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200053C RID: 1340
		public struct CAddCompostAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}

		// Token: 0x0200053E RID: 1342
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000F58 RID: 3928 RVA: 0x00041768 File Offset: 0x0003F968
			internal void OriginalLambdaBody(Entity nursery_entity, ref CDisplayDuration display, in CTakesDuration duration, in CItemHolder holder, in AddCompostToSeed.CAddCompostAfterDuration nursery)
			{
				CSeedling cseedling;
				bool flag = this.<>4__this.Require<CSeedling>(holder.HeldItem, out cseedling);
				if (!this.can_compost || !flag || cseedling.HasCompost || cseedling.Stage >= GreenhouseHelpers.SeedlingMaxStage - 1)
				{
					display.ShowWhenEmpty = false;
					return;
				}
				display.ShowWhenEmpty = true;
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				this.spent += GreenhouseHelpers.PerComposting;
				cseedling.HasCompost = true;
				this.ctx.Set<CSeedling>(holder.HeldItem, cseedling);
			}

			// Token: 0x06000F59 RID: 3929 RVA: 0x000417FE File Offset: 0x0003F9FE
			public void ReadFromDisplayClass(ref AddCompostToSeed.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.can_compost = displayClass.can_compost;
				this.spent = displayClass.spent;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000F5A RID: 3930 RVA: 0x00041830 File Offset: 0x0003FA30
			public void WriteToDisplayClass(ref AddCompostToSeed.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.can_compost = this.can_compost;
				displayClass.spent = this.spent;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000F5B RID: 3931 RVA: 0x00041864 File Offset: 0x0003FA64
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000F5C RID: 3932 RVA: 0x000418A8 File Offset: 0x0003FAA8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_nursery_entity.For(i);
					ref CDisplayDuration ptr = ref runtimes.runtime_display.For(i);
					ref CTakesDuration ptr2 = ref runtimes.runtime_duration.For(i);
					ref CItemHolder ptr3 = ref runtimes.runtime_holder.For(i);
					AddCompostToSeed.CAddCompostAfterDuration caddCompostAfterDuration = runtimes.runtime_nursery.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in caddCompostAfterDuration);
				}
			}

			// Token: 0x06000F5D RID: 3933 RVA: 0x00041941 File Offset: 0x0003FB41
			public void ScheduleTimeInitialize(AddCompostToSeed componentSystem, ref AddCompostToSeed.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000F5E RID: 3934 RVA: 0x0004195C File Offset: 0x0003FB5C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E98 RID: 3736
			public AddCompostToSeed <>4__this;

			// Token: 0x04000E99 RID: 3737
			public bool can_compost;

			// Token: 0x04000E9A RID: 3738
			public int spent;

			// Token: 0x04000E9B RID: 3739
			public EntityContext ctx;

			// Token: 0x04000E9C RID: 3740
			private AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E9D RID: 3741
			[NativeDisableUnsafePtrRestriction]
			private unsafe AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E9E RID: 3742
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200053F RID: 1343
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F5F RID: 3935 RVA: 0x00041980 File Offset: 0x0003FB80
				public void ScheduleTimeInitialize(AddCompostToSeed componentSystem)
				{
					this.forParameter_nursery_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_display.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_nursery.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F60 RID: 3936 RVA: 0x000419D0 File Offset: 0x0003FBD0
				public AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AddCompostToSeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_nursery_entity = this.forParameter_nursery_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_display = this.forParameter_display.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_nursery = this.forParameter_nursery.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E9F RID: 3743
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_nursery_entity;

				// Token: 0x04000EA0 RID: 3744
				private LambdaParameterValueProvider_IComponentData<CDisplayDuration> forParameter_display;

				// Token: 0x04000EA1 RID: 3745
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000EA2 RID: 3746
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000EA3 RID: 3747
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<AddCompostToSeed.CAddCompostAfterDuration> forParameter_nursery;

				// Token: 0x02000540 RID: 1344
				public struct Runtimes
				{
					// Token: 0x04000EA4 RID: 3748
					public LambdaParameterValueProvider_Entity.Runtime runtime_nursery_entity;

					// Token: 0x04000EA5 RID: 3749
					public LambdaParameterValueProvider_IComponentData<CDisplayDuration>.Runtime runtime_display;

					// Token: 0x04000EA6 RID: 3750
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000EA7 RID: 3751
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000EA8 RID: 3752
					public LambdaParameterValueProvider_IComponentData_Tag<AddCompostToSeed.CAddCompostAfterDuration>.Runtime runtime_nursery;
				}
			}
		}
	}
}
