using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200047A RID: 1146
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleEating : GameSystemBase
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x00036470 File Offset: 0x00034670
		protected override void Initialise()
		{
			base.Initialise();
			this.Messes = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMessDetails),
				typeof(CPosition)
			});
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CGroupEating) }));
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000364EC File Offset: 0x000346EC
		protected override void OnUpdate()
		{
			GroupHandleEating.<>c__DisplayClass2_0 CS$<>8__locals1 = default(GroupHandleEating.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.has_messes_cause_delay = base.HasStatus(RestaurantStatus.HeatSlowEatingNearMess);
			CS$<>8__locals1.messes = (CS$<>8__locals1.has_messes_cause_delay ? EntityLookup.Create<CMessDetails, CPosition>(this.Messes) : default(EntityLookup<CMessDetails, CPosition, NullType>));
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.messes).Dispose();
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00036634 File Offset: 0x00034834
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleEating.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0003666C File Offset: 0x0003486C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupEating>(),
				ComponentType.ReadWrite<CGroupMealPhase>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadWrite<CWaitingForItem>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000C1D RID: 3101
		private EntityQuery Messes;

		// Token: 0x04000C1E RID: 3102
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C1F RID: 3103
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200047C RID: 1148
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CBF RID: 3263 RVA: 0x00036744 File Offset: 0x00034944
			internal void OriginalLambdaBody(Entity e, ref CGroupMealPhase phase, ref CPatience patience, ref CGroupEating eating, ref DynamicBuffer<CWaitingForItem> waiting_for_items, in CCustomerSettings settings, in CPosition pos, in DynamicBuffer<CGroupMember> members)
			{
				float num = 1f;
				bool flag = true;
				patience.Factors &= ~DisplayedPatienceFactor.MessNearby;
				if (this.has_messes_cause_delay)
				{
					int room = this.<>4__this.TileManager.GetRoom(pos);
					foreach (EntityData<CMessDetails, CPosition, NullType> entityData in this.messes.Iterate())
					{
						if (entityData.Value1.CausesEatingDelay && room == this.<>4__this.TileManager.GetRoom(entityData.Value2))
						{
							patience.Factors |= DisplayedPatienceFactor.MessNearby;
							num *= 0.01f;
							flag = false;
							break;
						}
					}
				}
				eating.RemainingTime -= this.dt * num;
				int num2 = 1;
				bool flag2 = false;
				bool flag3 = false;
				CHalloweenOrder challoweenOrder;
				if (this.<>4__this.Require<CHalloweenOrder>(e, out challoweenOrder))
				{
					if (challoweenOrder.State == TrickTreatStates.TrickDoubleOrder)
					{
						flag2 = true;
					}
					if (challoweenOrder.State == TrickTreatStates.TrickExtraMess)
					{
						num2 *= 3;
					}
					if (challoweenOrder.State == TrickTreatStates.TreatBuffFloors)
					{
						flag3 = true;
						num2 *= 3;
					}
				}
				if (flag)
				{
					float value = global::UnityEngine.Random.value;
					float num3 = (float)num2;
					DynamicBuffer<CGroupMember> dynamicBuffer = members;
					if (value < num3 * (float)dynamicBuffer.Length * 0.4f * this.dt * settings.Ordering.MessFactor && !settings.Ordering.PreventMess)
					{
						dynamicBuffer = members;
						int num4 = 0;
						DynamicBuffer<CGroupMember> dynamicBuffer2 = members;
						CGroupMember cgroupMember = dynamicBuffer[global::UnityEngine.Random.Range(num4, dynamicBuffer2.Length)];
						Entity entity = this.ecb.CreateEntity();
						this.ecb.AddComponent<CPosition>(entity, this._ComponentDataFromEntity_CPosition_0[cgroupMember]);
						if (flag3)
						{
							this.ecb.AddComponent<CMessRequest>(entity, new CMessRequest
							{
								ID = AssetReference.BuffedFloor,
								OverwriteOtherMesses = true
							});
						}
						else
						{
							this.ecb.AddComponent<CMessRequest>(entity, new CMessRequest
							{
								ID = AssetReference.CustomerMess
							});
							CSoundEvent.Create(this.ecb, SoundEvent.MessCreated);
						}
					}
				}
				CCustomerSettings ccustomerSettings;
				for (int i = 0; i < waiting_for_items.Length; i++)
				{
					CWaitingForItem cwaitingForItem = waiting_for_items[i];
					if (cwaitingForItem.Extra != 0 && !cwaitingForItem.ExtraRequested && !cwaitingForItem.ExtraSatisfied && global::UnityEngine.Random.value < 0.2f * this.dt)
					{
						cwaitingForItem.ExtraRequested = true;
						waiting_for_items[i] = cwaitingForItem;
						ccustomerSettings = settings;
						patience = ccustomerSettings.NewPhase(PatienceReason.GetFoodDelivered);
						this.ecb.AddComponent<CGroupSuspendedEatingTime>(e, new CGroupSuspendedEatingTime
						{
							RemainingTime = eating.RemainingTime
						});
						this.ecb.RemoveComponent<CGroupEating>(e);
						this.ecb.AddComponent<CGroupAwaitingExtra>(e);
						this.ecb.AddComponent<CGroupStateChanged>(e);
						return;
					}
				}
				if (eating.RemainingTime > 0f)
				{
					return;
				}
				this.ecb.RemoveComponent<CEatingTimeFactor>(e);
				if (this._ComponentDataFromEntity_CGroupHasRepeatedOrder_1.HasComponent(e) || (!flag2 && global::UnityEngine.Random.value >= settings.Ordering.RepeatCourseModifier))
				{
					phase.Phase = phase.Phase.Next();
				}
				else
				{
					this.ecb.AddComponent<CGroupHasRepeatedOrder>(e);
				}
				ccustomerSettings = settings;
				patience = ccustomerSettings.NewPhase(PatienceReason.Thinking);
				this.ecb.RemoveComponent<CWaitingForItem>(e);
				this.ecb.RemoveComponent<CWaitingForItem.Marker>(e);
				this.ecb.RemoveComponent<CGroupEating>(e);
				this.ecb.AddComponent<CGroupChoosingOrder>(e);
				this.ecb.AddComponent<CGroupStateChanged>(e);
				if (this._ComponentDataFromEntity_CAssignedTable_2.HasComponent(e))
				{
					CAssignedTable cassignedTable = this._ComponentDataFromEntity_CAssignedTable_2[e];
					bool flag4 = false;
					DynamicBuffer<CGroupMember> dynamicBuffer = members;
					foreach (CGroupMember cgroupMember2 in dynamicBuffer)
					{
						flag4 |= this.<>4__this.Has<CCustomerHasLeftoversBag>(cgroupMember2);
					}
					if (!this.<>4__this.Has<CTableSpawnDirt>(cassignedTable))
					{
						this.ecb.AddComponent<CTableSpawnDirt>(cassignedTable, new CTableSpawnDirt
						{
							ReuseConsumables = true,
							BlockExtendedDirt = flag4
						});
					}
				}
			}

			// Token: 0x06000CC0 RID: 3264 RVA: 0x00036BA4 File Offset: 0x00034DA4
			public void ReadFromDisplayClass(ref GroupHandleEating.<>c__DisplayClass2_0 displayClass)
			{
				this.has_messes_cause_delay = displayClass.has_messes_cause_delay;
				this.<>4__this = displayClass.<>4__this;
				this.messes = displayClass.messes;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000CC1 RID: 3265 RVA: 0x00036BE2 File Offset: 0x00034DE2
			public void WriteToDisplayClass(ref GroupHandleEating.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.has_messes_cause_delay = this.has_messes_cause_delay;
				displayClass.<>4__this = this.<>4__this;
				displayClass.messes = this.messes;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000CC2 RID: 3266 RVA: 0x00036C20 File Offset: 0x00034E20
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CC3 RID: 3267 RVA: 0x00036C64 File Offset: 0x00034E64
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CGroupMealPhase ptr = ref runtimes.runtime_phase.For(i);
					ref CPatience ptr2 = ref runtimes.runtime_patience.For(i);
					ref CGroupEating ptr3 = ref runtimes.runtime_eating.For(i);
					DynamicBuffer<CWaitingForItem> dynamicBuffer = runtimes.runtime_waiting_for_items.For(i);
					ref CCustomerSettings ptr4 = ref runtimes.runtime_settings.For(i);
					ref CPosition ptr5 = ref runtimes.runtime_pos.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer2 = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref ptr2, ref ptr3, ref dynamicBuffer, in ptr4, in ptr5, in dynamicBuffer2);
				}
			}

			// Token: 0x06000CC4 RID: 3268 RVA: 0x00036D32 File Offset: 0x00034F32
			public void ScheduleTimeInitialize(GroupHandleEating componentSystem, ref GroupHandleEating.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CGroupHasRepeatedOrder_1 = componentSystem.GetComponentDataFromEntity<CGroupHasRepeatedOrder>(true);
				this._ComponentDataFromEntity_CAssignedTable_2 = componentSystem.GetComponentDataFromEntity<CAssignedTable>(true);
			}

			// Token: 0x06000CC5 RID: 3269 RVA: 0x00036D74 File Offset: 0x00034F74
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C25 RID: 3109
			public bool has_messes_cause_delay;

			// Token: 0x04000C26 RID: 3110
			public GroupHandleEating <>4__this;

			// Token: 0x04000C27 RID: 3111
			public EntityLookup<CMessDetails, CPosition, NullType> messes;

			// Token: 0x04000C28 RID: 3112
			public float dt;

			// Token: 0x04000C29 RID: 3113
			public EntityCommandBuffer ecb;

			// Token: 0x04000C2A RID: 3114
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x04000C2B RID: 3115
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupHasRepeatedOrder> _ComponentDataFromEntity_CGroupHasRepeatedOrder_1;

			// Token: 0x04000C2C RID: 3116
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAssignedTable> _ComponentDataFromEntity_CAssignedTable_2;

			// Token: 0x04000C2D RID: 3117
			private GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C2E RID: 3118
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C2F RID: 3119
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200047D RID: 1149
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CC6 RID: 3270 RVA: 0x00036D98 File Offset: 0x00034F98
				public void ScheduleTimeInitialize(GroupHandleEating componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_eating.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_waiting_for_items.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CC7 RID: 3271 RVA: 0x00036E10 File Offset: 0x00035010
				public GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleEating.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_phase = this.forParameter_phase.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_eating = this.forParameter_eating.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_waiting_for_items = this.forParameter_waiting_for_items.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C30 RID: 3120
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C31 RID: 3121
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x04000C32 RID: 3122
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000C33 RID: 3123
				private LambdaParameterValueProvider_IComponentData<CGroupEating> forParameter_eating;

				// Token: 0x04000C34 RID: 3124
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_waiting_for_items;

				// Token: 0x04000C35 RID: 3125
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000C36 RID: 3126
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000C37 RID: 3127
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x0200047E RID: 1150
				public struct Runtimes
				{
					// Token: 0x04000C38 RID: 3128
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C39 RID: 3129
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000C3A RID: 3130
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000C3B RID: 3131
					public LambdaParameterValueProvider_IComponentData<CGroupEating>.Runtime runtime_eating;

					// Token: 0x04000C3C RID: 3132
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_waiting_for_items;

					// Token: 0x04000C3D RID: 3133
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000C3E RID: 3134
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000C3F RID: 3135
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;
				}
			}
		}
	}
}
