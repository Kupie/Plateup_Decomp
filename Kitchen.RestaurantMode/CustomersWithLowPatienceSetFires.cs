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
	// Token: 0x0200024A RID: 586
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class CustomersWithLowPatienceSetFires : GameSystemBase
	{
		// Token: 0x0600070B RID: 1803 RVA: 0x00022CC8 File Offset: 0x00020EC8
		protected override void OnUpdate()
		{
			CustomersWithLowPatienceSetFires.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CustomersWithLowPatienceSetFires.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.HasStatus(RestaurantStatus.HeatLowPatienceStartsFires))
			{
				return;
			}
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00022DAC File Offset: 0x00020FAC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CustomersWithLowPatienceSetFires.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00022DE4 File Offset: 0x00020FE4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CPatience>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400059C RID: 1436
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400059D RID: 1437
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200024C RID: 588
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000711 RID: 1809 RVA: 0x00022E8C File Offset: 0x0002108C
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> members, in CPatience patience, in CCustomerSettings settings, in CAssignedTable table)
			{
				DynamicBuffer<CTableSetParts> dynamicBuffer;
				if (!this.<>4__this.RequireBuffer<CTableSetParts>(table.Table, out dynamicBuffer))
				{
					return;
				}
				if (!patience.Active || patience.RemainingTime > 0.25f)
				{
					return;
				}
				if (patience.Reason != PatienceReason.GetFoodDelivered && patience.Reason != PatienceReason.Service && patience.Reason != PatienceReason.WaitForFood)
				{
					return;
				}
				float num = 0.05f;
				if (global::UnityEngine.Random.value < num * this.dt)
				{
					foreach (CTableSetParts ctableSetParts in dynamicBuffer)
					{
						if (this.<>4__this.Has<CAppliance>(ctableSetParts))
						{
							this.ecb.AddComponent<CIsOnFire>(ctableSetParts);
						}
					}
				}
			}

			// Token: 0x06000712 RID: 1810 RVA: 0x00022F58 File Offset: 0x00021158
			public void ReadFromDisplayClass(ref CustomersWithLowPatienceSetFires.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000713 RID: 1811 RVA: 0x00022F7E File Offset: 0x0002117E
			public void WriteToDisplayClass(ref CustomersWithLowPatienceSetFires.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000714 RID: 1812 RVA: 0x00022FA4 File Offset: 0x000211A4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000715 RID: 1813 RVA: 0x00022FE8 File Offset: 0x000211E8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_patience.For(i), runtimes.runtime_settings.For(i), runtimes.runtime_table.For(i));
				}
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x00023081 File Offset: 0x00021281
			public void ScheduleTimeInitialize(CustomersWithLowPatienceSetFires componentSystem, ref CustomersWithLowPatienceSetFires.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000717 RID: 1815 RVA: 0x0002309C File Offset: 0x0002129C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005A1 RID: 1441
			public CustomersWithLowPatienceSetFires <>4__this;

			// Token: 0x040005A2 RID: 1442
			public float dt;

			// Token: 0x040005A3 RID: 1443
			public EntityCommandBuffer ecb;

			// Token: 0x040005A4 RID: 1444
			private CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005A5 RID: 1445
			[NativeDisableUnsafePtrRestriction]
			private unsafe CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005A6 RID: 1446
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200024D RID: 589
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000718 RID: 1816 RVA: 0x000230C0 File Offset: 0x000212C0
				public void ScheduleTimeInitialize(CustomersWithLowPatienceSetFires componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000719 RID: 1817 RVA: 0x00023110 File Offset: 0x00021310
				public CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CustomersWithLowPatienceSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005A7 RID: 1447
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005A8 RID: 1448
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x040005A9 RID: 1449
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x040005AA RID: 1450
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x040005AB RID: 1451
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x0200024E RID: 590
				public struct Runtimes
				{
					// Token: 0x040005AC RID: 1452
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040005AD RID: 1453
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;

					// Token: 0x040005AE RID: 1454
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x040005AF RID: 1455
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x040005B0 RID: 1456
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;
				}
			}
		}
	}
}
