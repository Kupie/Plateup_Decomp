using System;
using System.Collections.Generic;
using Controllers;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000020 RID: 32
	public class ActivateCraneModeViaPing : RestaurantSystem
	{
		// Token: 0x06000050 RID: 80 RVA: 0x000040EC File Offset: 0x000022EC
		protected override void Initialise()
		{
			this.PlayersWithoutCraneMode = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CInputData)
			}).None(new ComponentType[] { typeof(CActivatingCraneMode) }) });
			this.Upgrade = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeAdvancedBuildMode) });
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004198 File Offset: 0x00002398
		protected override void OnUpdate()
		{
			ActivateCraneModeViaPing.<>c__DisplayClass4_0 CS$<>8__locals1 = default(ActivateCraneModeViaPing.<>c__DisplayClass4_0);
			CS$<>8__locals1.<>4__this = this;
			bool flag = !this.Upgrade.IsEmpty;
			base.EntityManager.AddComponent<CActivatingCraneMode>(this.PlayersWithoutCraneMode);
			this.TogglingCraneMode.Clear();
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			foreach (Entity entity in this.TogglingCraneMode)
			{
				if (base.Has<CIsCraneMode>(entity))
				{
					base.Unset<CIsCraneMode>(entity);
				}
				else if (flag)
				{
					base.Set<CIsCraneMode>(entity);
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004337 File Offset: 0x00002537
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ActivateCraneModeViaPing.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000436C File Offset: 0x0000256C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CActivatingCraneMode>(),
				ComponentType.ReadWrite<CBlockPing>(),
				ComponentType.ReadOnly<CInputData>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000037 RID: 55
		private EntityQuery PlayersWithoutCraneMode;

		// Token: 0x04000038 RID: 56
		private HashSet<Entity> TogglingCraneMode = new HashSet<Entity>();

		// Token: 0x04000039 RID: 57
		private EntityQuery Upgrade;

		// Token: 0x0400003A RID: 58
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400003B RID: 59
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000022 RID: 34
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000057 RID: 87 RVA: 0x00004404 File Offset: 0x00002604
			internal void OriginalLambdaBody(Entity e, ref CActivatingCraneMode crane_mode, ref CBlockPing block_ping, in CInputData inputs)
			{
				if (crane_mode.IsDeactivated)
				{
					if (inputs.State.SecondaryAction2 == ButtonState.Released)
					{
						crane_mode.Reactivate();
					}
				}
				else if (inputs.State.SecondaryAction2 == ButtonState.Held)
				{
					crane_mode.Progress += this.dt;
				}
				else
				{
					crane_mode.Progress = 0f;
				}
				block_ping.IsEnablingCraneMode |= crane_mode.Progress > 0.3f;
				block_ping.IsEnablingCraneMode &= inputs.State.SecondaryAction2 > ButtonState.Up;
				if (crane_mode.IsComplete)
				{
					this.<>4__this.TogglingCraneMode.Add(e);
					crane_mode.Deactivate();
				}
			}

			// Token: 0x06000058 RID: 88 RVA: 0x000044AC File Offset: 0x000026AC
			public void ReadFromDisplayClass(ref ActivateCraneModeViaPing.<>c__DisplayClass4_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000059 RID: 89 RVA: 0x000044C6 File Offset: 0x000026C6
			public void WriteToDisplayClass(ref ActivateCraneModeViaPing.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x0600005A RID: 90 RVA: 0x000044E0 File Offset: 0x000026E0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00004524 File Offset: 0x00002724
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_crane_mode.For(i), runtimes.runtime_block_ping.For(i), runtimes.runtime_inputs.For(i));
				}
			}

			// Token: 0x0600005C RID: 92 RVA: 0x000045A6 File Offset: 0x000027A6
			public void ScheduleTimeInitialize(ActivateCraneModeViaPing componentSystem, ref ActivateCraneModeViaPing.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600005D RID: 93 RVA: 0x000045C0 File Offset: 0x000027C0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400003E RID: 62
			public float dt;

			// Token: 0x0400003F RID: 63
			public ActivateCraneModeViaPing <>4__this;

			// Token: 0x04000040 RID: 64
			private ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000041 RID: 65
			[NativeDisableUnsafePtrRestriction]
			private unsafe ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000042 RID: 66
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000023 RID: 35
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600005E RID: 94 RVA: 0x000045E1 File Offset: 0x000027E1
				public void ScheduleTimeInitialize(ActivateCraneModeViaPing componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_crane_mode.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_block_ping.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_inputs.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600005F RID: 95 RVA: 0x00004618 File Offset: 0x00002818
				public ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ActivateCraneModeViaPing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_crane_mode = this.forParameter_crane_mode.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_block_ping = this.forParameter_block_ping.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_inputs = this.forParameter_inputs.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000043 RID: 67
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000044 RID: 68
				private LambdaParameterValueProvider_IComponentData<CActivatingCraneMode> forParameter_crane_mode;

				// Token: 0x04000045 RID: 69
				private LambdaParameterValueProvider_IComponentData<CBlockPing> forParameter_block_ping;

				// Token: 0x04000046 RID: 70
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInputData> forParameter_inputs;

				// Token: 0x02000024 RID: 36
				public struct Runtimes
				{
					// Token: 0x04000047 RID: 71
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000048 RID: 72
					public LambdaParameterValueProvider_IComponentData<CActivatingCraneMode>.Runtime runtime_crane_mode;

					// Token: 0x04000049 RID: 73
					public LambdaParameterValueProvider_IComponentData<CBlockPing>.Runtime runtime_block_ping;

					// Token: 0x0400004A RID: 74
					public LambdaParameterValueProvider_IComponentData<CInputData>.Runtime runtime_inputs;
				}
			}
		}
	}
}
