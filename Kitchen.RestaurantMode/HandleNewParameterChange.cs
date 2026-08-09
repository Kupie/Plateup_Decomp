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
	// Token: 0x02000199 RID: 409
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class HandleNewParameterChange : RestaurantSystem
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x00019954 File Offset: 0x00017B54
		protected override void OnUpdate()
		{
			HandleNewParameterChange.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HandleNewParameterChange.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00019A10 File Offset: 0x00017C10
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleNewParameterChange.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00019A48 File Offset: 0x00017C48
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CNewParameterChange>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CProgressionOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003FD RID: 1021
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003FE RID: 1022
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200019B RID: 411
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000549 RID: 1353 RVA: 0x00019AE4 File Offset: 0x00017CE4
			internal void OriginalLambdaBody(Entity e, in CNewParameterChange change)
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
				ParameterEffect parameterEffect = unlockCard.Effects[change.Index] as ParameterEffect;
				if (parameterEffect == null)
				{
					Debug.LogError(string.Format("Added incorrect handler for {0}, {1}", change.ID, change.Index));
					return;
				}
				SKitchenParameters singleton = this.<>4__this.GetSingleton<SKitchenParameters>();
				singleton.Parameters = singleton.Parameters.Add(parameterEffect.Parameters);
				this.<>4__this.SetSingleton<SKitchenParameters>(singleton);
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x0600054A RID: 1354 RVA: 0x00019BED File Offset: 0x00017DED
			public void ReadFromDisplayClass(ref HandleNewParameterChange.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600054B RID: 1355 RVA: 0x00019C07 File Offset: 0x00017E07
			public void WriteToDisplayClass(ref HandleNewParameterChange.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600054C RID: 1356 RVA: 0x00019C24 File Offset: 0x00017E24
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600054D RID: 1357 RVA: 0x00019C68 File Offset: 0x00017E68
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x00019CCC File Offset: 0x00017ECC
			public void ScheduleTimeInitialize(HandleNewParameterChange componentSystem, ref HandleNewParameterChange.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x00019CE4 File Offset: 0x00017EE4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000401 RID: 1025
			public HandleNewParameterChange <>4__this;

			// Token: 0x04000402 RID: 1026
			public EntityCommandBuffer ecb;

			// Token: 0x04000403 RID: 1027
			private HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000404 RID: 1028
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000405 RID: 1029
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200019C RID: 412
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000550 RID: 1360 RVA: 0x00019D05 File Offset: 0x00017F05
				public void ScheduleTimeInitialize(HandleNewParameterChange componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000551 RID: 1361 RVA: 0x00019D24 File Offset: 0x00017F24
				public HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleNewParameterChange.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000406 RID: 1030
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000407 RID: 1031
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CNewParameterChange> forParameter_change;

				// Token: 0x0200019D RID: 413
				public struct Runtimes
				{
					// Token: 0x04000408 RID: 1032
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000409 RID: 1033
					public LambdaParameterValueProvider_IComponentData<CNewParameterChange>.Runtime runtime_change;
				}
			}
		}
	}
}
