using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200046A RID: 1130
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleAwaitingExtra : GameSystemBase
	{
		// Token: 0x06000C89 RID: 3209 RVA: 0x00034B70 File Offset: 0x00032D70
		protected override void OnUpdate()
		{
			GroupHandleAwaitingExtra.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GroupHandleAwaitingExtra.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00034C2C File Offset: 0x00032E2C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleAwaitingExtra.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00034C64 File Offset: 0x00032E64
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupAwaitingExtra>(),
				ComponentType.ReadWrite<CGroupMealPhase>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadWrite<CGroupReward>(),
				ComponentType.ReadOnly<CWaitingForItem>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000BBE RID: 3006
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000BBF RID: 3007
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200046C RID: 1132
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C8F RID: 3215 RVA: 0x00034D3C File Offset: 0x00032F3C
			internal void OriginalLambdaBody(Entity e, ref CGroupMealPhase phase, ref CPatience patience, ref CGroupReward reward, in DynamicBuffer<CWaitingForItem> order, in CCustomerSettings settings, in CPosition pos)
			{
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CWaitingForItem> dynamicBuffer = order;
					if (num2 >= dynamicBuffer.Length)
					{
						goto Block_4;
					}
					dynamicBuffer = order;
					CWaitingForItem cwaitingForItem = dynamicBuffer[num];
					if (cwaitingForItem.Extra != 0 && cwaitingForItem.ExtraRequested && !cwaitingForItem.ExtraSatisfied)
					{
						break;
					}
					num++;
				}
				return;
				Block_4:
				CCustomerSettings ccustomerSettings = settings;
				patience = ccustomerSettings.NewPhase(PatienceReason.Eating);
				float num3 = settings.Patience.Eating;
				CGroupSuspendedEatingTime cgroupSuspendedEatingTime;
				if (this.<>4__this.Require<CGroupSuspendedEatingTime>(e, out cgroupSuspendedEatingTime))
				{
					num3 = cgroupSuspendedEatingTime.RemainingTime;
				}
				this.ecb.RemoveComponent<CGroupAwaitingExtra>(e);
				this.ecb.AddComponent<CGroupEating>(e, new CGroupEating
				{
					RemainingTime = num3
				});
				this.ecb.AddComponent<CGroupStateChanged>(e);
			}

			// Token: 0x06000C90 RID: 3216 RVA: 0x00034E03 File Offset: 0x00033003
			public void ReadFromDisplayClass(ref GroupHandleAwaitingExtra.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000C91 RID: 3217 RVA: 0x00034E1D File Offset: 0x0003301D
			public void WriteToDisplayClass(ref GroupHandleAwaitingExtra.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000C92 RID: 3218 RVA: 0x00034E38 File Offset: 0x00033038
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C93 RID: 3219 RVA: 0x00034E7C File Offset: 0x0003307C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CGroupMealPhase ptr = ref runtimes.runtime_phase.For(i);
					ref CPatience ptr2 = ref runtimes.runtime_patience.For(i);
					ref CGroupReward ptr3 = ref runtimes.runtime_reward.For(i);
					DynamicBuffer<CWaitingForItem> dynamicBuffer = runtimes.runtime_order.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref ptr2, ref ptr3, in dynamicBuffer, runtimes.runtime_settings.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000C94 RID: 3220 RVA: 0x00034F33 File Offset: 0x00033133
			public void ScheduleTimeInitialize(GroupHandleAwaitingExtra componentSystem, ref GroupHandleAwaitingExtra.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000C95 RID: 3221 RVA: 0x00034F4C File Offset: 0x0003314C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000BC2 RID: 3010
			public GroupHandleAwaitingExtra <>4__this;

			// Token: 0x04000BC3 RID: 3011
			public EntityCommandBuffer ecb;

			// Token: 0x04000BC4 RID: 3012
			private GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000BC5 RID: 3013
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000BC6 RID: 3014
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200046D RID: 1133
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C96 RID: 3222 RVA: 0x00034F70 File Offset: 0x00033170
				public void ScheduleTimeInitialize(GroupHandleAwaitingExtra componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_reward.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_order.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C97 RID: 3223 RVA: 0x00034FD8 File Offset: 0x000331D8
				public GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleAwaitingExtra.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_phase = this.forParameter_phase.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_reward = this.forParameter_reward.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_order = this.forParameter_order.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000BC7 RID: 3015
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000BC8 RID: 3016
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x04000BC9 RID: 3017
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000BCA RID: 3018
				private LambdaParameterValueProvider_IComponentData<CGroupReward> forParameter_reward;

				// Token: 0x04000BCB RID: 3019
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_order;

				// Token: 0x04000BCC RID: 3020
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000BCD RID: 3021
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200046E RID: 1134
				public struct Runtimes
				{
					// Token: 0x04000BCE RID: 3022
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000BCF RID: 3023
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000BD0 RID: 3024
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000BD1 RID: 3025
					public LambdaParameterValueProvider_IComponentData<CGroupReward>.Runtime runtime_reward;

					// Token: 0x04000BD2 RID: 3026
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_order;

					// Token: 0x04000BD3 RID: 3027
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000BD4 RID: 3028
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
