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
	// Token: 0x02000148 RID: 328
	public class BringNextCustomerAfterDuration : GameSystemBase
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x0001392D File Offset: 0x00011B2D
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00013960 File Offset: 0x00011B60
		protected override void OnUpdate()
		{
			BringNextCustomerAfterDuration.<>c__DisplayClass2_0 CS$<>8__locals1 = default(BringNextCustomerAfterDuration.<>c__DisplayClass2_0);
			CS$<>8__locals1.should_accelerate = false;
			CS$<>8__locals1.position = default(Vector3);
			CS$<>8__locals1.accelerator_id = 0;
			ForEachLambdaJobDescription entities = base.Entities;
			BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.should_accelerate)
			{
				CSoundEvent.Create(base.EntityManager, SoundEvent.BookingDeskRing);
				if (base.Has<SPracticeMode>())
				{
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(SpawnPracticeCats.CRequestNewPracticeCustomers) });
					return;
				}
				STime orCreate = base.GetOrCreate<STime>();
				SDay orCreate2 = base.GetOrCreate<SDay>();
				using (NativeArray<CScheduledCustomer> nativeArray = this.ScheduledCustomers.ToComponentDataArray<CScheduledCustomer>(Allocator.Temp))
				{
					float num = 1f;
					foreach (CScheduledCustomer cscheduledCustomer in nativeArray)
					{
						if (cscheduledCustomer.TimeOfDay >= orCreate.TimeOfDay && cscheduledCustomer.TimeOfDay < num)
						{
							num = cscheduledCustomer.TimeOfDay;
						}
					}
					num = Mathf.Max(num, orCreate.TimeOfDay);
					orCreate.TimeOfDay = num;
					orCreate.TimeOfDayUnbounded = num;
					orCreate.SecondsSinceDayBegan = num * orCreate.DayLength;
					base.Set<STime>(orCreate);
					int num2 = 3 + orCreate2.Day / 2;
					if (num2 > 0)
					{
						CSoundEvent.Create(base.EntityManager, SoundEvent.ItemDelivered);
						EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
						Entity entity = commandBuffer.CreateEntity();
						commandBuffer.AddComponent<CMoneyPopup>(entity, new CMoneyPopup
						{
							Change = num2
						});
						commandBuffer.AddComponent<CPosition>(entity, new CPosition(CS$<>8__locals1.position));
						commandBuffer.AddComponent<CLifetime>(entity, new CLifetime(1f));
						commandBuffer.AddComponent<CRequiresView>(entity, new CRequiresView
						{
							Type = ViewType.MoneyPopup
						});
						MoneyTracker.AddEvent(new EntityContext(base.EntityManager, commandBuffer), CS$<>8__locals1.accelerator_id, num2);
						this._SingletonEntityQuery_SMoney_37.SetSingleton<SMoney>(this._SingletonEntityQuery_SMoney_36.GetSingleton<SMoney>().Amount + num2);
					}
				}
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00013D20 File Offset: 0x00011F20
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = BringNextCustomerAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SMoney_36 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_37 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00013DAC File Offset: 0x00011FAC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CAccelerateTimeAfterDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002FB RID: 763
		private EntityQuery ScheduledCustomers;

		// Token: 0x040002FC RID: 764
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002FD RID: 765
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040002FE RID: 766
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_36;

		// Token: 0x040002FF RID: 767
		private EntityQuery _SingletonEntityQuery_SMoney_37;

		// Token: 0x0200014A RID: 330
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000447 RID: 1095 RVA: 0x00013E78 File Offset: 0x00012078
			internal void OriginalLambdaBody(Entity desk, in CTakesDuration duration, in CAppliance app, in CPosition pos, in CAccelerateTimeAfterDuration accelerate)
			{
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				this.should_accelerate = true;
				this.position = pos;
				this.accelerator_id = app;
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x00013EC5 File Offset: 0x000120C5
			public void ReadFromDisplayClass(ref BringNextCustomerAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				this.should_accelerate = displayClass.should_accelerate;
				this.position = displayClass.position;
				this.accelerator_id = displayClass.accelerator_id;
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x00013EEB File Offset: 0x000120EB
			public void WriteToDisplayClass(ref BringNextCustomerAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.should_accelerate = this.should_accelerate;
				displayClass.position = this.position;
				displayClass.accelerator_id = this.accelerator_id;
			}

			// Token: 0x0600044A RID: 1098 RVA: 0x00013F14 File Offset: 0x00012114
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600044B RID: 1099 RVA: 0x00013F58 File Offset: 0x00012158
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_desk.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					ref CAppliance ptr2 = ref runtimes.runtime_app.For(i);
					ref CPosition ptr3 = ref runtimes.runtime_pos.For(i);
					CAccelerateTimeAfterDuration caccelerateTimeAfterDuration = runtimes.runtime_accelerate.For(i);
					this.OriginalLambdaBody(entity, in ptr, in ptr2, in ptr3, in caccelerateTimeAfterDuration);
				}
			}

			// Token: 0x0600044C RID: 1100 RVA: 0x00013FF1 File Offset: 0x000121F1
			public void ScheduleTimeInitialize(BringNextCustomerAfterDuration componentSystem, ref BringNextCustomerAfterDuration.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600044D RID: 1101 RVA: 0x0001400C File Offset: 0x0001220C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000303 RID: 771
			public bool should_accelerate;

			// Token: 0x04000304 RID: 772
			public Vector3 position;

			// Token: 0x04000305 RID: 773
			public int accelerator_id;

			// Token: 0x04000306 RID: 774
			private BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000307 RID: 775
			[NativeDisableUnsafePtrRestriction]
			private unsafe BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000308 RID: 776
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200014B RID: 331
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600044E RID: 1102 RVA: 0x00014030 File Offset: 0x00012230
				public void ScheduleTimeInitialize(BringNextCustomerAfterDuration componentSystem)
				{
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_accelerate.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600044F RID: 1103 RVA: 0x00014080 File Offset: 0x00012280
				public BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new BringNextCustomerAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_accelerate = this.forParameter_accelerate.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000309 RID: 777
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_desk;

				// Token: 0x0400030A RID: 778
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400030B RID: 779
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

				// Token: 0x0400030C RID: 780
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0400030D RID: 781
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CAccelerateTimeAfterDuration> forParameter_accelerate;

				// Token: 0x0200014C RID: 332
				public struct Runtimes
				{
					// Token: 0x0400030E RID: 782
					public LambdaParameterValueProvider_Entity.Runtime runtime_desk;

					// Token: 0x0400030F RID: 783
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000310 RID: 784
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;

					// Token: 0x04000311 RID: 785
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000312 RID: 786
					public LambdaParameterValueProvider_IComponentData_Tag<CAccelerateTimeAfterDuration>.Runtime runtime_accelerate;
				}
			}
		}
	}
}
