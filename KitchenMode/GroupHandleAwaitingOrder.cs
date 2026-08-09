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
	// Token: 0x0200046F RID: 1135
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleAwaitingOrder : GameSystemBase
	{
		// Token: 0x06000C98 RID: 3224 RVA: 0x00035088 File Offset: 0x00033288
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CGroupAwaitingOrder) }));
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000350EC File Offset: 0x000332EC
		protected override void OnUpdate()
		{
			GroupHandleAwaitingOrder.<>c__DisplayClass3_0 CS$<>8__locals1 = default(GroupHandleAwaitingOrder.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			CS$<>8__locals1.time = base.Time.TotalTime;
			CS$<>8__locals1.profit = 0f;
			CS$<>8__locals1.is_money = base.HasSingleton<SMoney>();
			CS$<>8__locals1.twitch_name_list = base.World.GetExistingSystem<TwitchNameList>();
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if ((CS$<>8__locals1.profit > 0f) & CS$<>8__locals1.is_money)
			{
				this._SingletonEntityQuery_SMoney_9.SetSingleton<SMoney>(this._SingletonEntityQuery_SMoney_8.GetSingleton<SMoney>().Amount + CS$<>8__locals1.profit.ProbabilisticRound());
			}
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00035290 File Offset: 0x00033490
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleAwaitingOrder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SMoney_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0003531C File Offset: 0x0003351C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupAwaitingOrder>(),
				ComponentType.ReadWrite<CGroupMealPhase>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadWrite<CGroupReward>(),
				ComponentType.ReadOnly<CWaitingForItem>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000BD5 RID: 3029
		private EntityQuery Players;

		// Token: 0x04000BD6 RID: 3030
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000BD7 RID: 3031
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000BD8 RID: 3032
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_8;

		// Token: 0x04000BD9 RID: 3033
		private EntityQuery _SingletonEntityQuery_SMoney_9;

		// Token: 0x02000470 RID: 1136
		private struct CChangeOrderCooldown : IComponentData
		{
			// Token: 0x04000BDA RID: 3034
			public float Timeout;
		}

		// Token: 0x02000472 RID: 1138
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C9F RID: 3231 RVA: 0x000353F4 File Offset: 0x000335F4
			internal void OriginalLambdaBody(Entity e, ref CGroupMealPhase phase, ref CPatience patience, ref CGroupReward reward, in DynamicBuffer<CWaitingForItem> order, in CCustomerSettings settings, in CPosition pos)
			{
				bool flag = true;
				bool flag2 = true;
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CWaitingForItem> dynamicBuffer = order;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = order;
					CWaitingForItem cwaitingForItem = dynamicBuffer[num];
					flag2 &= cwaitingForItem.Satisfied || (cwaitingForItem.IsSide && settings.Ordering.SidesOptional);
					flag &= !cwaitingForItem.Satisfied;
					flag &= !this.<>4__this.Has<COriginalOrderBeforePiecemeal>(cwaitingForItem.Item);
					num++;
				}
				CHalloweenOrder challoweenOrder;
				bool flag3 = this.<>4__this.Require<CHalloweenOrder>(e, out challoweenOrder);
				bool flag4 = this._ComponentDataFromEntity_CGroupForceChangedMind_0.HasComponent(e);
				bool flag5 = this._ComponentDataFromEntity_CGroupTriggerChangedMind_1.HasComponent(e);
				bool flag6 = flag3 && challoweenOrder.State == TrickTreatStates.TrickChangeOrders;
				if ((flag && flag6) || flag4 || (!this._ComponentDataFromEntity_CGroupHasChangedMind_2.HasComponent(e) && ((flag && patience.RemainingTime > 0.9f) || flag5)))
				{
					bool flag7 = flag5 || flag4 || global::UnityEngine.Random.value < settings.Ordering.ChangeMindModifier * this.dt;
					GroupHandleAwaitingOrder.CChangeOrderCooldown cchangeOrderCooldown;
					bool flag8 = (!this.<>4__this.Require<GroupHandleAwaitingOrder.CChangeOrderCooldown>(e, out cchangeOrderCooldown) || this.time >= cchangeOrderCooldown.Timeout) && flag6 && global::UnityEngine.Random.value < 0.1f * this.dt;
					if (flag7 || flag8)
					{
						this.ecb.RemoveComponent<CWaitingForItem>(e);
						this.ecb.RemoveComponent<CWaitingForItem.Marker>(e);
						this.ecb.RemoveComponent<CGroupAwaitingOrder>(e);
						if (flag4)
						{
							this.ecb.RemoveComponent<CGroupForceChangedMind>(e);
						}
						if (flag5)
						{
							this.ecb.RemoveComponent<CGroupTriggerChangedMind>(e);
						}
						this.ecb.AddComponent<CGroupReadyToOrder>(e);
						this.ecb.AddComponent<CGroupPromptedForOrder>(e);
						this.ecb.AddComponent<CGroupStateChanged>(e);
						this.ecb.AddComponent<CGroupHasChangedMind>(e);
						if (flag8)
						{
							if (this.<>4__this.Has<GroupHandleAwaitingOrder.CChangeOrderCooldown>(e))
							{
								this.ecb.SetComponent<GroupHandleAwaitingOrder.CChangeOrderCooldown>(e, new GroupHandleAwaitingOrder.CChangeOrderCooldown
								{
									Timeout = this.time + 10f
								});
							}
							else
							{
								this.ecb.AddComponent<GroupHandleAwaitingOrder.CChangeOrderCooldown>(e, new GroupHandleAwaitingOrder.CChangeOrderCooldown
								{
									Timeout = this.time + 10f
								});
							}
							CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTrick);
						}
						return;
					}
				}
				if (!flag2)
				{
					return;
				}
				CCustomerSettings ccustomerSettings = settings;
				patience = ccustomerSettings.NewPhase(PatienceReason.Eating);
				CEatingTimeFactor ceatingTimeFactor;
				this.<>4__this.Require<CEatingTimeFactor>(e, out ceatingTimeFactor);
				this.ecb.RemoveComponent<CGroupAwaitingOrder>(e);
				this.ecb.AddComponent<CGroupEating>(e, new CGroupEating
				{
					RemainingTime = settings.Patience.Eating * ceatingTimeFactor.Factor
				});
				this.ecb.AddComponent<CGroupStateChanged>(e);
				DynamicBuffer<CGroupMember> dynamicBuffer2 = this._BufferFromEntity_CGroupMember_3[e];
				int num3 = ((float)reward * settings.Ordering.PriceModifier).ProbabilisticRound();
				reward += num3;
				CommitCompletedGroups.AddEvent(this.ctx, e, 0, num3);
				if (flag3)
				{
					TrickTreatStates state = challoweenOrder.State;
					if (state != TrickTreatStates.TrickNoPayment)
					{
						if (state == TrickTreatStates.TreatDoubleMoney)
						{
							CommitCompletedGroups.AddEvent(this.ctx, e, 0, reward);
							reward *= 2;
							CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTreat);
							CommitCompletedGroups.CommitGroup(this.ctx, e, false);
						}
						else
						{
							CommitCompletedGroups.CommitGroup(this.ctx, e, false);
						}
					}
					else
					{
						reward = 0;
						CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTrick);
						CommitCompletedGroups.CommitGroup(this.ctx, e, true);
					}
				}
				else
				{
					CommitCompletedGroups.CommitGroup(this.ctx, e, false);
				}
				int num4 = 0;
				foreach (CGroupMember cgroupMember in dynamicBuffer2)
				{
					num4 += this.twitch_name_list.GetBits(cgroupMember.Customer);
				}
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CMoneyPopup>(entity, new CMoneyPopup
				{
					Change = reward,
					TwitchBits = num4
				});
				this.ecb.AddComponent<CPosition>(entity, new CPosition(pos));
				this.ecb.AddComponent<CLifetime>(entity, new CLifetime(1f));
				this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
				{
					Type = (this.is_money ? ViewType.MoneyPopup : ViewType.LovePopup)
				});
				this.profit += (float)reward;
				reward.Amount = 0;
			}

			// Token: 0x06000CA0 RID: 3232 RVA: 0x00035908 File Offset: 0x00033B08
			public void ReadFromDisplayClass(ref GroupHandleAwaitingOrder.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
				this.time = displayClass.time;
				this.ecb = displayClass.ecb;
				this.ctx = displayClass.ctx;
				this.twitch_name_list = displayClass.twitch_name_list;
				this.is_money = displayClass.is_money;
				this.profit = displayClass.profit;
			}

			// Token: 0x06000CA1 RID: 3233 RVA: 0x00035978 File Offset: 0x00033B78
			public void WriteToDisplayClass(ref GroupHandleAwaitingOrder.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
				displayClass.time = this.time;
				displayClass.ecb = this.ecb;
				displayClass.ctx = this.ctx;
				displayClass.twitch_name_list = this.twitch_name_list;
				displayClass.is_money = this.is_money;
				displayClass.profit = this.profit;
			}

			// Token: 0x06000CA2 RID: 3234 RVA: 0x000359E8 File Offset: 0x00033BE8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CA3 RID: 3235 RVA: 0x00035A2C File Offset: 0x00033C2C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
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

			// Token: 0x06000CA4 RID: 3236 RVA: 0x00035AE4 File Offset: 0x00033CE4
			public void ScheduleTimeInitialize(GroupHandleAwaitingOrder componentSystem, ref GroupHandleAwaitingOrder.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CGroupForceChangedMind_0 = componentSystem.GetComponentDataFromEntity<CGroupForceChangedMind>(true);
				this._ComponentDataFromEntity_CGroupTriggerChangedMind_1 = componentSystem.GetComponentDataFromEntity<CGroupTriggerChangedMind>(true);
				this._ComponentDataFromEntity_CGroupHasChangedMind_2 = componentSystem.GetComponentDataFromEntity<CGroupHasChangedMind>(true);
				this._BufferFromEntity_CGroupMember_3 = componentSystem.GetBufferFromEntity<CGroupMember>(false);
			}

			// Token: 0x06000CA5 RID: 3237 RVA: 0x00035B3C File Offset: 0x00033D3C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000BE3 RID: 3043
			public GroupHandleAwaitingOrder <>4__this;

			// Token: 0x04000BE4 RID: 3044
			public float dt;

			// Token: 0x04000BE5 RID: 3045
			public float time;

			// Token: 0x04000BE6 RID: 3046
			public EntityCommandBuffer ecb;

			// Token: 0x04000BE7 RID: 3047
			public EntityContext ctx;

			// Token: 0x04000BE8 RID: 3048
			public TwitchNameList twitch_name_list;

			// Token: 0x04000BE9 RID: 3049
			public bool is_money;

			// Token: 0x04000BEA RID: 3050
			public float profit;

			// Token: 0x04000BEB RID: 3051
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupForceChangedMind> _ComponentDataFromEntity_CGroupForceChangedMind_0;

			// Token: 0x04000BEC RID: 3052
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupTriggerChangedMind> _ComponentDataFromEntity_CGroupTriggerChangedMind_1;

			// Token: 0x04000BED RID: 3053
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupHasChangedMind> _ComponentDataFromEntity_CGroupHasChangedMind_2;

			// Token: 0x04000BEE RID: 3054
			[NoAlias]
			private BufferFromEntity<CGroupMember> _BufferFromEntity_CGroupMember_3;

			// Token: 0x04000BEF RID: 3055
			private GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000BF0 RID: 3056
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000BF1 RID: 3057
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000473 RID: 1139
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CA6 RID: 3238 RVA: 0x00035B60 File Offset: 0x00033D60
				public void ScheduleTimeInitialize(GroupHandleAwaitingOrder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_reward.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_order.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CA7 RID: 3239 RVA: 0x00035BC8 File Offset: 0x00033DC8
				public GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleAwaitingOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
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

				// Token: 0x04000BF2 RID: 3058
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000BF3 RID: 3059
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x04000BF4 RID: 3060
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000BF5 RID: 3061
				private LambdaParameterValueProvider_IComponentData<CGroupReward> forParameter_reward;

				// Token: 0x04000BF6 RID: 3062
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_order;

				// Token: 0x04000BF7 RID: 3063
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000BF8 RID: 3064
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000474 RID: 1140
				public struct Runtimes
				{
					// Token: 0x04000BF9 RID: 3065
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000BFA RID: 3066
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000BFB RID: 3067
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000BFC RID: 3068
					public LambdaParameterValueProvider_IComponentData<CGroupReward>.Runtime runtime_reward;

					// Token: 0x04000BFD RID: 3069
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_order;

					// Token: 0x04000BFE RID: 3070
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000BFF RID: 3071
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
