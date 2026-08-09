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
	// Token: 0x020004D6 RID: 1238
	public class UpdateCustomerImpatience : GameSystemBase
	{
		// Token: 0x06000DFA RID: 3578 RVA: 0x0003BE74 File Offset: 0x0003A074
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPosition)
			});
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) }));
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0003BEF0 File Offset: 0x0003A0F0
		protected override void OnUpdate()
		{
			UpdateCustomerImpatience.<>c__DisplayClass2_0 CS$<>8__locals1 = default(UpdateCustomerImpatience.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (base.Has<SCheatNoPatienceDecrease>())
			{
				return;
			}
			if (base.Has<RestartDayPopup.SPopup>())
			{
				return;
			}
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			int num = this.Players.CalculateEntityCount();
			CS$<>8__locals1.player_factor = DifficultyHelpers.PatiencePlayerCountModifier(num);
			CS$<>8__locals1.player_positions = this.Players.ToComponentDataArray<CPosition>(Allocator.TempJob);
			CS$<>8__locals1.lose_patience_in_room = base.HasStatus(RestaurantStatus.CustomersLosePatienceInRoom);
			CS$<>8__locals1.has_queue = false;
			if (base.HasSingleton<SQueueMarker>())
			{
				CS$<>8__locals1.has_queue = base.GetBuffer<CQueue>(this._SingletonEntityQuery_SQueueMarker_12.GetSingletonEntity()).Length > 0;
			}
			CS$<>8__locals1.default_archetype = this.DefaultArchetype;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.player_positions.Dispose();
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0003C0B8 File Offset: 0x0003A2B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateCustomerImpatience.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SQueueMarker_12 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SQueueMarker>() });
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0003C120 File Offset: 0x0003A320
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCustomerGroup>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupLeaving>(),
				ComponentType.ReadWrite<CGroupStartLeaving>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000D51 RID: 3409
		private EntityQuery Players;

		// Token: 0x04000D52 RID: 3410
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D53 RID: 3411
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000D54 RID: 3412
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SQueueMarker_12;

		// Token: 0x020004D8 RID: 1240
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000E01 RID: 3585 RVA: 0x0003C20C File Offset: 0x0003A40C
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, in DynamicBuffer<CGroupMember> group, in CCustomerSettings settings, in CPosition pos)
			{
				if (!patience.Active)
				{
					return;
				}
				if (this._ComponentDataFromEntity_CGivePatienceReset_0.HasComponent(e))
				{
					patience.RemainingTime = patience.StartTime;
					this.ecb.RemoveComponent<GroupUsePatienceReset.CGivePatienceReset>(e);
					return;
				}
				float num = 1f;
				if (this.has_queue && settings.Patience.InfinitePatienceIfQueue)
				{
					num = 0f;
				}
				if (!this.<>4__this.Has<CAtTable>(e) && !this.<>4__this.Has<CAssignedStand>(e))
				{
					num = 0f;
				}
				int num2 = (this.lose_patience_in_room ? this.<>4__this.TileManager.GetRoom(pos) : 0);
				bool flag = false;
				bool flag2 = false;
				if (settings.Patience.BonusPatienceWhenNearby | this.lose_patience_in_room)
				{
					for (int i = 0; i < this.player_positions.Length; i++)
					{
						CPosition cposition = this.player_positions[i];
						if (settings.Patience.BonusPatienceWhenNearby && (cposition.Position - pos).Chebyshev() < 2f)
						{
							flag2 = true;
						}
						if (this.lose_patience_in_room && num2 == this.<>4__this.TileManager.GetRoom(cposition))
						{
							DynamicBuffer<CGroupMember> dynamicBuffer = group;
							foreach (CGroupMember cgroupMember in dynamicBuffer)
							{
								CPosition cposition2;
								if (this.<>4__this.Require<CPosition>(cgroupMember, out cposition2))
								{
									Vector3 vector = cposition.Position - cposition2.Position;
									if (vector.sqrMagnitude < 25f)
									{
										Vector3 vector2 = cposition2.Forward(1f);
										if (Vector3.Dot(vector.normalized, vector2) > 1f - Mathf.Cos(0.7853982f))
										{
											flag = true;
										}
									}
								}
							}
						}
					}
				}
				if (flag && patience.Reason != PatienceReason.GetFoodDelivered)
				{
					num *= 4f;
				}
				if (flag2)
				{
					num *= 0.5f;
				}
				patience.Factors = DisplayedPatienceFactor.None;
				settings.AddPatience(ref patience, -this.dt * num * this.player_factor, false);
				patience.LastUpdateRate = num;
				patience.Factors |= (flag ? DisplayedPatienceFactor.PlayerInView : DisplayedPatienceFactor.None);
				patience.Factors |= (flag2 ? DisplayedPatienceFactor.PlayerNearby : DisplayedPatienceFactor.None);
				if (patience.RemainingTime <= 0f)
				{
					this.ecb.AddComponent<CGroupStartLeaving>(e);
					if (settings.Patience.DestroyTableIfLeave)
					{
						if (!this._ComponentDataFromEntity_CAssignedTable_1.HasComponent(e))
						{
							return;
						}
						CAssignedTable cassignedTable = this._ComponentDataFromEntity_CAssignedTable_1[e];
						using (NativeArray<CTableSetParts>.Enumerator enumerator2 = this._BufferFromEntity_CTableSetParts_2[cassignedTable].GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								CTableSetParts ctableSetParts = enumerator2.Current;
								this.ecb.AddComponent<CIsBroken>(ctableSetParts);
							}
							return;
						}
					}
					this.ecb.AddComponent<CLoseLifeEvent>(this.ecb.CreateEntity(this.default_archetype));
				}
			}

			// Token: 0x06000E02 RID: 3586 RVA: 0x0003C53C File Offset: 0x0003A73C
			public void ReadFromDisplayClass(ref UpdateCustomerImpatience.<>c__DisplayClass2_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.has_queue = displayClass.has_queue;
				this.<>4__this = displayClass.<>4__this;
				this.lose_patience_in_room = displayClass.lose_patience_in_room;
				this.player_positions = displayClass.player_positions;
				this.dt = displayClass.dt;
				this.player_factor = displayClass.player_factor;
				this.default_archetype = displayClass.default_archetype;
			}

			// Token: 0x06000E03 RID: 3587 RVA: 0x0003C5AC File Offset: 0x0003A7AC
			public void WriteToDisplayClass(ref UpdateCustomerImpatience.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.has_queue = this.has_queue;
				displayClass.<>4__this = this.<>4__this;
				displayClass.lose_patience_in_room = this.lose_patience_in_room;
				displayClass.player_positions = this.player_positions;
				displayClass.dt = this.dt;
				displayClass.player_factor = this.player_factor;
				displayClass.default_archetype = this.default_archetype;
			}

			// Token: 0x06000E04 RID: 3588 RVA: 0x0003C61C File Offset: 0x0003A81C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000E05 RID: 3589 RVA: 0x0003C660 File Offset: 0x0003A860
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in dynamicBuffer, runtimes.runtime_settings.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000E06 RID: 3590 RVA: 0x0003C6F9 File Offset: 0x0003A8F9
			public void ScheduleTimeInitialize(UpdateCustomerImpatience componentSystem, ref UpdateCustomerImpatience.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CGivePatienceReset_0 = componentSystem.GetComponentDataFromEntity<GroupUsePatienceReset.CGivePatienceReset>(true);
				this._ComponentDataFromEntity_CAssignedTable_1 = componentSystem.GetComponentDataFromEntity<CAssignedTable>(true);
				this._BufferFromEntity_CTableSetParts_2 = componentSystem.GetBufferFromEntity<CTableSetParts>(false);
			}

			// Token: 0x06000E07 RID: 3591 RVA: 0x0003C738 File Offset: 0x0003A938
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D5D RID: 3421
			public EntityCommandBuffer ecb;

			// Token: 0x04000D5E RID: 3422
			public bool has_queue;

			// Token: 0x04000D5F RID: 3423
			public UpdateCustomerImpatience <>4__this;

			// Token: 0x04000D60 RID: 3424
			public bool lose_patience_in_room;

			// Token: 0x04000D61 RID: 3425
			public NativeArray<CPosition> player_positions;

			// Token: 0x04000D62 RID: 3426
			public float dt;

			// Token: 0x04000D63 RID: 3427
			public float player_factor;

			// Token: 0x04000D64 RID: 3428
			public EntityArchetype default_archetype;

			// Token: 0x04000D65 RID: 3429
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<GroupUsePatienceReset.CGivePatienceReset> _ComponentDataFromEntity_CGivePatienceReset_0;

			// Token: 0x04000D66 RID: 3430
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAssignedTable> _ComponentDataFromEntity_CAssignedTable_1;

			// Token: 0x04000D67 RID: 3431
			[NoAlias]
			private BufferFromEntity<CTableSetParts> _BufferFromEntity_CTableSetParts_2;

			// Token: 0x04000D68 RID: 3432
			private UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D69 RID: 3433
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D6A RID: 3434
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004D9 RID: 1241
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000E08 RID: 3592 RVA: 0x0003C75C File Offset: 0x0003A95C
				public void ScheduleTimeInitialize(UpdateCustomerImpatience componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000E09 RID: 3593 RVA: 0x0003C7AC File Offset: 0x0003A9AC
				public UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateCustomerImpatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D6B RID: 3435
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D6C RID: 3436
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000D6D RID: 3437
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x04000D6E RID: 3438
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000D6F RID: 3439
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020004DA RID: 1242
				public struct Runtimes
				{
					// Token: 0x04000D70 RID: 3440
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D71 RID: 3441
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000D72 RID: 3442
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x04000D73 RID: 3443
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000D74 RID: 3444
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
