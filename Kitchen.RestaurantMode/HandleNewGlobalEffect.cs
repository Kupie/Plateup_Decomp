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
	// Token: 0x0200018F RID: 399
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class HandleNewGlobalEffect : RestaurantSystem
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00018D38 File Offset: 0x00016F38
		protected override void OnUpdate()
		{
			HandleNewGlobalEffect.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HandleNewGlobalEffect.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00018DF4 File Offset: 0x00016FF4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleNewGlobalEffect.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00018E2C File Offset: 0x0001702C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CNewEffectUnlock>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CProgressionOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003D3 RID: 979
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003D4 RID: 980
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000191 RID: 401
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600052A RID: 1322 RVA: 0x00018EC8 File Offset: 0x000170C8
			internal void OriginalLambdaBody(Entity e, in CNewEffectUnlock change)
			{
				UnlockCard unlockCard;
				if (!this.<>4__this.Data.TryGet<UnlockCard>(change.ID, out unlockCard, false))
				{
					Debug.LogError(string.Format("Tried to add missing card {0}", change.ID));
					return;
				}
				if (unlockCard.Effects.Count <= change.Index)
				{
					Debug.LogError(string.Format("Added card with missing index {0}, {1}/{2}", change.ID, change.Index, unlockCard.Effects.Count));
					return;
				}
				GlobalEffect globalEffect = unlockCard.Effects[change.Index] as GlobalEffect;
				if (globalEffect == null)
				{
					Debug.LogError(string.Format("Added incorrect handler for {0}, {1}", change.ID, change.Index));
					return;
				}
				EffectHelpers.AddApplianceEffectComponents(this.ecb, e, globalEffect);
				this.ecb.RemoveComponent<CNewEffectUnlock>(e);
			}

			// Token: 0x0600052B RID: 1323 RVA: 0x00018FAD File Offset: 0x000171AD
			public void ReadFromDisplayClass(ref HandleNewGlobalEffect.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600052C RID: 1324 RVA: 0x00018FC7 File Offset: 0x000171C7
			public void WriteToDisplayClass(ref HandleNewGlobalEffect.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600052D RID: 1325 RVA: 0x00018FE4 File Offset: 0x000171E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600052E RID: 1326 RVA: 0x00019028 File Offset: 0x00017228
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x0600052F RID: 1327 RVA: 0x0001908C File Offset: 0x0001728C
			public void ScheduleTimeInitialize(HandleNewGlobalEffect componentSystem, ref HandleNewGlobalEffect.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000530 RID: 1328 RVA: 0x000190A4 File Offset: 0x000172A4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003D7 RID: 983
			public HandleNewGlobalEffect <>4__this;

			// Token: 0x040003D8 RID: 984
			public EntityCommandBuffer ecb;

			// Token: 0x040003D9 RID: 985
			private HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003DA RID: 986
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003DB RID: 987
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000192 RID: 402
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000531 RID: 1329 RVA: 0x000190C5 File Offset: 0x000172C5
				public void ScheduleTimeInitialize(HandleNewGlobalEffect componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000532 RID: 1330 RVA: 0x000190E4 File Offset: 0x000172E4
				public HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleNewGlobalEffect.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003DC RID: 988
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003DD RID: 989
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CNewEffectUnlock> forParameter_change;

				// Token: 0x02000193 RID: 403
				public struct Runtimes
				{
					// Token: 0x040003DE RID: 990
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003DF RID: 991
					public LambdaParameterValueProvider_IComponentData<CNewEffectUnlock>.Runtime runtime_change;
				}
			}
		}
	}
}
