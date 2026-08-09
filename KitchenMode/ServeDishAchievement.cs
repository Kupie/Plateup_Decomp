using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200003F RID: 63
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	[UpdateBefore(typeof(GroupHandleAwaitingOrder))]
	public class ServeDishAchievement : AchievementManager
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00003FC0 File Offset: 0x000021C0
		protected override string Identifier
		{
			get
			{
				return this.AchievementIdentifier;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool SkipRateLimit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003FC8 File Offset: 0x000021C8
		protected override void OnUpdate()
		{
			this.Unlocks.Clear();
			ForEachLambdaJobDescription entities = base.Entities;
			ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			foreach (string text in this.Unlocks)
			{
				this.UnlockDish(text);
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000040B0 File Offset: 0x000022B0
		public void UnlockDish(string id)
		{
			float num;
			if (this.LastAchieveTimes.TryGetValue(id, out num) && num < base.Time.TotalTime + 5f)
			{
				return;
			}
			this.LastAchieveTimes[id] = base.Time.TotalTime;
			base.Unlock(id);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000041B8 File Offset: 0x000023B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ServeDishAchievement.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000041F0 File Offset: 0x000023F0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CWaitingForItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000085 RID: 133
		protected string AchievementIdentifier = string.Empty;

		// Token: 0x04000086 RID: 134
		protected Dictionary<string, float> LastAchieveTimes = new Dictionary<string, float>();

		// Token: 0x04000087 RID: 135
		private List<string> Unlocks = new List<string>();

		// Token: 0x04000088 RID: 136
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000089 RID: 137
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000040 RID: 64
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000B8 RID: 184 RVA: 0x00004253 File Offset: 0x00002453
			public void OriginalLambdaBody(Entity e, [In] ref DynamicBuffer<CWaitingForItem> waiting)
			{
				this.hostInstance.<OnUpdate>b__7_0(e, in waiting);
			}

			// Token: 0x060000B9 RID: 185 RVA: 0x00004268 File Offset: 0x00002468
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000BA RID: 186 RVA: 0x000042AC File Offset: 0x000024AC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CWaitingForItem> dynamicBuffer = runtimes.runtime_waiting.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x060000BB RID: 187 RVA: 0x00004318 File Offset: 0x00002518
			public void ScheduleTimeInitialize(ServeDishAchievement componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060000BC RID: 188 RVA: 0x00004330 File Offset: 0x00002530
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400008A RID: 138
			public ServeDishAchievement hostInstance;

			// Token: 0x0400008B RID: 139
			private ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400008C RID: 140
			[NativeDisableUnsafePtrRestriction]
			private unsafe ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400008D RID: 141
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000041 RID: 65
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000BD RID: 189 RVA: 0x00004351 File Offset: 0x00002551
				public void ScheduleTimeInitialize(ServeDishAchievement componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_waiting.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000BE RID: 190 RVA: 0x00004370 File Offset: 0x00002570
				public ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ServeDishAchievement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_waiting = this.forParameter_waiting.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400008E RID: 142
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400008F RID: 143
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_waiting;

				// Token: 0x02000042 RID: 66
				public struct Runtimes
				{
					// Token: 0x04000090 RID: 144
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000091 RID: 145
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_waiting;
				}
			}
		}
	}
}
