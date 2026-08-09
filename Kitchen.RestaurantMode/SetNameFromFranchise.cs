using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000130 RID: 304
	public class SetNameFromFranchise : RestaurantSystem
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x000127EC File Offset: 0x000109EC
		protected override void Initialise()
		{
			base.Initialise();
			this.HasRun = base.GetEntityQuery(new ComponentType[] { typeof(SetNameFromFranchise.CHasRun) });
			this.Nameplates = base.GetEntityQuery(new ComponentType[] { typeof(CRenameRestaurant) });
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012850 File Offset: 0x00010A50
		protected override void OnUpdate()
		{
			SetNameFromFranchise.<>c__DisplayClass4_0 CS$<>8__locals1 = default(SetNameFromFranchise.<>c__DisplayClass4_0);
			if (!this.HasRun.IsEmpty)
			{
				return;
			}
			Entity entity;
			if (!base.RequireEntity<SKitchenLayout>(out entity))
			{
				return;
			}
			CS$<>8__locals1.incoming_name = "";
			CFranchiseItem cfranchiseItem;
			if (base.Require<CFranchiseItem>(entity, out cfranchiseItem))
			{
				CS$<>8__locals1.incoming_name = cfranchiseItem.Name;
			}
			else
			{
				CStartingName cstartingName;
				if (!base.Require<CStartingName>(entity, out cstartingName))
				{
					base.Set<SetNameFromFranchise.CHasRun>();
					return;
				}
				CS$<>8__locals1.incoming_name = in cstartingName.Name;
			}
			base.Set<SRestaurantStartingName>(new SRestaurantStartingName
			{
				Name = CS$<>8__locals1.incoming_name
			});
			if (this.Nameplates.IsEmpty)
			{
				return;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.Set<SetNameFromFranchise.CHasRun>();
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000129D0 File Offset: 0x00010BD0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetNameFromFranchise.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012A08 File Offset: 0x00010C08
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CRenameRestaurant>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002C8 RID: 712
		private EntityQuery HasRun;

		// Token: 0x040002C9 RID: 713
		private EntityQuery Nameplates;

		// Token: 0x040002CA RID: 714
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002CB RID: 715
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000131 RID: 305
		private struct CHasRun : IComponentData
		{
		}

		// Token: 0x02000133 RID: 307
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000406 RID: 1030 RVA: 0x00012A6B File Offset: 0x00010C6B
			internal void OriginalLambdaBody(Entity e, ref CRenameRestaurant name)
			{
				name.Name = this.incoming_name;
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x00012A79 File Offset: 0x00010C79
			public void ReadFromDisplayClass(ref SetNameFromFranchise.<>c__DisplayClass4_0 displayClass)
			{
				this.incoming_name = displayClass.incoming_name;
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x00012A87 File Offset: 0x00010C87
			public void WriteToDisplayClass(ref SetNameFromFranchise.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.incoming_name = this.incoming_name;
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x00012A98 File Offset: 0x00010C98
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600040A RID: 1034 RVA: 0x00012ADC File Offset: 0x00010CDC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_name.For(i));
				}
			}

			// Token: 0x0600040B RID: 1035 RVA: 0x00012B40 File Offset: 0x00010D40
			public void ScheduleTimeInitialize(SetNameFromFranchise componentSystem, ref SetNameFromFranchise.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x00012B58 File Offset: 0x00010D58
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002CD RID: 717
			public FixedString64 incoming_name;

			// Token: 0x040002CE RID: 718
			private SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002CF RID: 719
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002D0 RID: 720
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000134 RID: 308
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600040D RID: 1037 RVA: 0x00012B79 File Offset: 0x00010D79
				public void ScheduleTimeInitialize(SetNameFromFranchise componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_name.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600040E RID: 1038 RVA: 0x00012B98 File Offset: 0x00010D98
				public SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetNameFromFranchise.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_name = this.forParameter_name.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002D1 RID: 721
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002D2 RID: 722
				private LambdaParameterValueProvider_IComponentData<CRenameRestaurant> forParameter_name;

				// Token: 0x02000135 RID: 309
				public struct Runtimes
				{
					// Token: 0x040002D3 RID: 723
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002D4 RID: 724
					public LambdaParameterValueProvider_IComponentData<CRenameRestaurant>.Runtime runtime_name;
				}
			}
		}
	}
}
