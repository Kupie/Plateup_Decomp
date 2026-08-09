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
	// Token: 0x0200007C RID: 124
	public class SendCatsToWait : FranchiseSystem
	{
		// Token: 0x0600016E RID: 366 RVA: 0x000091B8 File Offset: 0x000073B8
		protected override void Initialise()
		{
			base.Initialise();
			this.LeavingPets = base.GetEntityQuery(new ComponentType[] { typeof(CGroupLeaving) });
			this.PetRequests = base.GetEntityQuery(new ComponentType[] { typeof(CWaitingForItem) });
			base.RequireForUpdate(this.LeavingPets);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00009228 File Offset: 0x00007428
		protected override void OnUpdate()
		{
			SendCatsToWait.<>c__DisplayClass3_0 CS$<>8__locals1 = default(SendCatsToWait.<>c__DisplayClass3_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.AddComponent<CGroupWait>(this.LeavingPets);
			base.EntityManager.RemoveComponent<CGroupLeaving>(this.LeavingPets);
			base.EntityManager.RemoveComponent<CWaitingForItem>(this.PetRequests);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00009334 File Offset: 0x00007534
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SendCatsToWait.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000936C File Offset: 0x0000756C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupLeaving>(),
				ComponentType.ReadWrite<CGroupMealPhase>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000134 RID: 308
		private EntityQuery LeavingPets;

		// Token: 0x04000135 RID: 309
		private EntityQuery PetRequests;

		// Token: 0x04000136 RID: 310
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000137 RID: 311
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200007E RID: 126
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000175 RID: 373 RVA: 0x00009424 File Offset: 0x00007624
			internal void OriginalLambdaBody(Entity e, ref CGroupMealPhase phase, ref CPatience patience, in CCustomerSettings settings, in DynamicBuffer<CGroupMember> group)
			{
				phase.Phase = MenuPhase.Starter;
				CCustomerSettings ccustomerSettings = settings;
				patience = ccustomerSettings.NewPhase(PatienceReason.Queue);
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					CPosition cposition = new Vector3((float)global::UnityEngine.Random.Range(-3, 5), 0f, 0f);
					dynamicBuffer = group;
					this.ecb.AddComponent<CMoveToLocation>(dynamicBuffer[num], new CMoveToLocation
					{
						Location = cposition,
						DesiredFacing = cposition + global::UnityEngine.Random.insideUnitCircle.normalized,
						StoppingDistance = 0.5f
					});
					dynamicBuffer = group;
					this.ecb.RemoveComponent<CCustomerLeaving>(dynamicBuffer[num]);
					num++;
				}
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00009514 File Offset: 0x00007714
			public void ReadFromDisplayClass(ref SendCatsToWait.<>c__DisplayClass3_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000177 RID: 375 RVA: 0x00009522 File Offset: 0x00007722
			public void WriteToDisplayClass(ref SendCatsToWait.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000178 RID: 376 RVA: 0x00009530 File Offset: 0x00007730
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00009574 File Offset: 0x00007774
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CGroupMealPhase ptr = ref runtimes.runtime_phase.For(i);
					ref CPatience ptr2 = ref runtimes.runtime_patience.For(i);
					ref CCustomerSettings ptr3 = ref runtimes.runtime_settings.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref ptr2, in ptr3, in dynamicBuffer);
				}
			}

			// Token: 0x0600017A RID: 378 RVA: 0x0000960D File Offset: 0x0000780D
			public void ScheduleTimeInitialize(SendCatsToWait componentSystem, ref SendCatsToWait.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00009628 File Offset: 0x00007828
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000139 RID: 313
			public EntityCommandBuffer ecb;

			// Token: 0x0400013A RID: 314
			private SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400013B RID: 315
			[NativeDisableUnsafePtrRestriction]
			private unsafe SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400013C RID: 316
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200007F RID: 127
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600017C RID: 380 RVA: 0x0000964C File Offset: 0x0000784C
				public void ScheduleTimeInitialize(SendCatsToWait componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600017D RID: 381 RVA: 0x0000969C File Offset: 0x0000789C
				public SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SendCatsToWait.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_phase = this.forParameter_phase.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400013D RID: 317
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400013E RID: 318
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x0400013F RID: 319
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000140 RID: 320
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000141 RID: 321
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000080 RID: 128
				public struct Runtimes
				{
					// Token: 0x04000142 RID: 322
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000143 RID: 323
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000144 RID: 324
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000145 RID: 325
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000146 RID: 326
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
