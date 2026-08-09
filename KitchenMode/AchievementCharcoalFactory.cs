using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200000B RID: 11
	public class AchievementCharcoalFactory : AchievementManager
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000023D5 File Offset: 0x000005D5
		protected override string Identifier
		{
			get
			{
				return "CHARCOAL_FACTORY";
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023DC File Offset: 0x000005DC
		protected override void OnUpdate()
		{
			AchievementCharcoalFactory.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AchievementCharcoalFactory.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.is_achieved = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.is_achieved)
			{
				base.Unlock(null);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000024AC File Offset: 0x000006AC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AchievementCharcoalFactory.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000024E4 File Offset: 0x000006E4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CAffectedBy>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000012 RID: 18
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000013 RID: 19
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200000D RID: 13
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600001D RID: 29 RVA: 0x0000257C File Offset: 0x0000077C
			internal void OriginalLambdaBody(Entity e, in CAppliance app, in DynamicBuffer<CAffectedBy> affected_by, in CItemHolder holder)
			{
				if (this.is_achieved)
				{
					return;
				}
				if (app.ID != AssetReference.DangerHob)
				{
					return;
				}
				CItemUndergoingProcess citemUndergoingProcess;
				if (!this.<>4__this.Require<CItemUndergoingProcess>(holder.HeldItem, out citemUndergoingProcess))
				{
					return;
				}
				DynamicBuffer<CAffectedBy> dynamicBuffer = affected_by;
				foreach (CAffectedBy caffectedBy in dynamicBuffer)
				{
					CAppliance cappliance;
					CAppliesEffect cappliesEffect;
					if (this.<>4__this.Require<CAppliance>(caffectedBy.Entity, out cappliance) && this.<>4__this.Require<CAppliesEffect>(caffectedBy.Entity, out cappliesEffect) && cappliesEffect.IsActive && cappliance.ID == AssetReference.GasOverride)
					{
						this.is_achieved = true;
					}
				}
			}

			// Token: 0x0600001E RID: 30 RVA: 0x00002644 File Offset: 0x00000844
			public void ReadFromDisplayClass(ref AchievementCharcoalFactory.<>c__DisplayClass2_0 displayClass)
			{
				this.is_achieved = displayClass.is_achieved;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x0600001F RID: 31 RVA: 0x0000265E File Offset: 0x0000085E
			public void WriteToDisplayClass(ref AchievementCharcoalFactory.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.is_achieved = this.is_achieved;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000020 RID: 32 RVA: 0x00002678 File Offset: 0x00000878
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000021 RID: 33 RVA: 0x000026BC File Offset: 0x000008BC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CAppliance ptr = ref runtimes.runtime_app.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, in ptr, in dynamicBuffer, runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002746 File Offset: 0x00000946
			public void ScheduleTimeInitialize(AchievementCharcoalFactory componentSystem, ref AchievementCharcoalFactory.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000023 RID: 35 RVA: 0x00002760 File Offset: 0x00000960
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000016 RID: 22
			public bool is_achieved;

			// Token: 0x04000017 RID: 23
			public AchievementCharcoalFactory <>4__this;

			// Token: 0x04000018 RID: 24
			private AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000019 RID: 25
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400001A RID: 26
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200000E RID: 14
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000024 RID: 36 RVA: 0x00002781 File Offset: 0x00000981
				public void ScheduleTimeInitialize(AchievementCharcoalFactory componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000025 RID: 37 RVA: 0x000027B8 File Offset: 0x000009B8
				public AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementCharcoalFactory.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400001B RID: 27
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400001C RID: 28
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

				// Token: 0x0400001D RID: 29
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x0400001E RID: 30
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x0200000F RID: 15
				public struct Runtimes
				{
					// Token: 0x0400001F RID: 31
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000020 RID: 32
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;

					// Token: 0x04000021 RID: 33
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;

					// Token: 0x04000022 RID: 34
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}
		}
	}
}
