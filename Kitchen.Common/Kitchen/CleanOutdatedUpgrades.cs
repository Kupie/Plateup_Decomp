using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000468 RID: 1128
	public class CleanOutdatedUpgrades : GenericSystemBase
	{
		// Token: 0x06000C5A RID: 3162 RVA: 0x000381D4 File Offset: 0x000363D4
		protected override void OnUpdate()
		{
			CleanOutdatedUpgrades.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CleanOutdatedUpgrades.<>c__DisplayClass0_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00038298 File Offset: 0x00036498
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanOutdatedUpgrades.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x000382D0 File Offset: 0x000364D0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CUpgrade>(),
				ComponentType.ReadOnly<CSettingUpgrade>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000BB5 RID: 2997
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000BB6 RID: 2998
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200046A RID: 1130
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C60 RID: 3168 RVA: 0x00038343 File Offset: 0x00036543
			internal void OriginalLambdaBody(Entity e, in CUpgrade upgrade, in CSettingUpgrade setting)
			{
				if (setting.SettingID == AssetReference.HalloweenSetting)
				{
					Debug.LogWarning("Clearing Halloween setting");
					this.ctx.Destroy(e);
				}
			}

			// Token: 0x06000C61 RID: 3169 RVA: 0x00038368 File Offset: 0x00036568
			public void ReadFromDisplayClass(ref CleanOutdatedUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000C62 RID: 3170 RVA: 0x00038376 File Offset: 0x00036576
			public void WriteToDisplayClass(ref CleanOutdatedUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000C63 RID: 3171 RVA: 0x00038384 File Offset: 0x00036584
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C64 RID: 3172 RVA: 0x000383C8 File Offset: 0x000365C8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_upgrade.For(i), runtimes.runtime_setting.For(i));
				}
			}

			// Token: 0x06000C65 RID: 3173 RVA: 0x0003843B File Offset: 0x0003663B
			public void ScheduleTimeInitialize(CleanOutdatedUpgrades componentSystem, ref CleanOutdatedUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000C66 RID: 3174 RVA: 0x00038454 File Offset: 0x00036654
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000BB8 RID: 3000
			public EntityContext ctx;

			// Token: 0x04000BB9 RID: 3001
			private CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000BBA RID: 3002
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000BBB RID: 3003
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200046B RID: 1131
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C67 RID: 3175 RVA: 0x00038475 File Offset: 0x00036675
				public void ScheduleTimeInitialize(CleanOutdatedUpgrades componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_upgrade.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_setting.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C68 RID: 3176 RVA: 0x000384A0 File Offset: 0x000366A0
				public CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanOutdatedUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_upgrade = this.forParameter_upgrade.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_setting = this.forParameter_setting.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000BBC RID: 3004
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000BBD RID: 3005
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CUpgrade> forParameter_upgrade;

				// Token: 0x04000BBE RID: 3006
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CSettingUpgrade> forParameter_setting;

				// Token: 0x0200046C RID: 1132
				public struct Runtimes
				{
					// Token: 0x04000BBF RID: 3007
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000BC0 RID: 3008
					public LambdaParameterValueProvider_IComponentData<CUpgrade>.Runtime runtime_upgrade;

					// Token: 0x04000BC1 RID: 3009
					public LambdaParameterValueProvider_IComponentData<CSettingUpgrade>.Runtime runtime_setting;
				}
			}
		}
	}
}
