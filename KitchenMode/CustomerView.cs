using System;
using System.Runtime.CompilerServices;
using MessagePack;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x020004E2 RID: 1250
	[Serializable]
	public class CustomerView : UpdatableObjectView<CustomerView.ViewData>
	{
		// Token: 0x06000E26 RID: 3622 RVA: 0x0003CC40 File Offset: 0x0003AE40
		public override void SetPosition(UpdateViewPositionData pos)
		{
			if (this == null)
			{
				return;
			}
			if (pos.Force || (base.transform.localPosition - pos.Position).Chebyshev() > 0.5f)
			{
				base.SetPosition(pos);
				this.Agent.Warp(pos.Position);
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void UpdatePosition()
		{
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0003CC9C File Offset: 0x0003AE9C
		private void Update()
		{
			this.Animator.SetFloat(CustomerView.Property, this.Agent.velocity.magnitude);
			this.Animator.SetBool(CustomerView.ShouldSit, this.Data.State == CCustomerState.State.AtTable);
			this.Animator.SetBool(CustomerView.ShouldQueue, this.Data.State == CCustomerState.State.Queue);
			if (this.Agent.enabled != this.AgentShouldBeActive)
			{
				this.Agent.enabled = this.AgentShouldBeActive;
			}
			if (Vector3.Distance(base.transform.localPosition, this.Data.MoveTarget) < 0.25f + this.Agent.stoppingDistance)
			{
				this.Agent.updateRotation = false;
				this.Rigidbody.MoveRotation(Quaternion.RotateTowards(this.Rigidbody.rotation, this.DesiredFacing, 360f * Time.deltaTime));
			}
			else
			{
				this.Agent.updateRotation = true;
			}
			if (this.Agent.enabled)
			{
				this.CheckForStuck();
				if (Vector3.Distance(this.Agent.destination, this.MovingToward) > 0.05f && this.Agent.isOnNavMesh)
				{
					this.MovingToward = this.Data.MoveTarget;
					this.Agent.SetDestination(this.Data.MoveTarget);
					if (this.Data.DesiredFacing != this.Data.MoveTarget)
					{
						this.DesiredFacing = Quaternion.LookRotation(this.Data.DesiredFacing - this.Data.MoveTarget, Vector3.up);
					}
				}
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0003CE50 File Offset: 0x0003B050
		private void CheckForStuck()
		{
			float time = Time.time;
			if (time - this.PositionTime > 2f)
			{
				this.PositionTime = time;
				Vector3 nextPosition = this.Agent.nextPosition;
				Vector3 vector = nextPosition - this.LastRecordedPosition;
				Vector3 vector2 = nextPosition - this.Agent.destination;
				this.LastRecordedPosition = nextPosition;
				if (vector2.sqrMagnitude > 0.001f && vector.sqrMagnitude < 2f)
				{
					if (this.StuckTime > 0.01f && time - this.StuckTime > 10f)
					{
						this.Agent.nextPosition = this.Data.MoveTarget;
						this.Agent.Warp(this.Data.MoveTarget);
						this.StuckTime = time;
					}
					this.Agent.ResetPath();
					this.Agent.SetDestination(this.Data.MoveTarget);
					this.Agent.enabled = false;
					return;
				}
				this.StuckTime = time;
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0003CF54 File Offset: 0x0003B154
		protected override void UpdateData(CustomerView.ViewData view_data)
		{
			if (this.BaseSpeed == 0f)
			{
				this.BaseSpeed = this.Agent.speed;
			}
			if (this.BaseAngularSpeed == 0f)
			{
				this.BaseAngularSpeed = this.Agent.angularSpeed;
			}
			CustomerView.ViewData data = this.Data;
			this.Data = view_data;
			if (Mathf.Abs(base.transform.position.y) > 0.001f)
			{
				Vector3 position = base.transform.position;
				position.y = 0f;
				base.transform.position = position;
			}
			if (this.LeftoversBag != null)
			{
				this.LeftoversBag.SetActive(this.Data.HasLeftoversBag);
			}
			if (this.Data.Scale != data.Scale)
			{
				base.transform.localScale = new Vector3(this.Data.Scale, this.Data.Scale, this.Data.Scale);
			}
			this.AgentShouldBeActive = this.Data.IsMoving && !this.Data.IsPaused;
			this.Agent.enabled = this.AgentShouldBeActive;
			this.Agent.stoppingDistance = this.Data.StoppingDistance;
			this.Agent.speed = this.BaseSpeed * view_data.Speed;
			this.Agent.angularSpeed = this.BaseAngularSpeed * view_data.Speed;
			if (this.Agent.enabled && this.Data.MoveTarget != this.MovingToward && this.Agent.isOnNavMesh)
			{
				this.MovingToward = this.Data.MoveTarget;
				this.Agent.SetDestination(this.Data.MoveTarget);
				if (this.Data.DesiredFacing != this.Data.MoveTarget)
				{
					this.DesiredFacing = Quaternion.LookRotation(this.Data.DesiredFacing - this.Data.MoveTarget, Vector3.up);
				}
			}
			if (data.IsPaused != this.Data.IsPaused)
			{
				this.Rigidbody.isKinematic = this.Data.IsPaused;
			}
		}

		// Token: 0x04000D85 RID: 3461
		[SerializeField]
		[Header("References")]
		private NavMeshAgent Agent;

		// Token: 0x04000D86 RID: 3462
		[SerializeField]
		private Rigidbody Rigidbody;

		// Token: 0x04000D87 RID: 3463
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000D88 RID: 3464
		[SerializeField]
		[FormerlySerializedAs("TakeawayBag")]
		private GameObject LeftoversBag;

		// Token: 0x04000D89 RID: 3465
		[Header("Configuration")]
		private Vector3 MovingToward;

		// Token: 0x04000D8A RID: 3466
		private Quaternion DesiredFacing = Quaternion.identity;

		// Token: 0x04000D8B RID: 3467
		private CustomerView.ViewData Data;

		// Token: 0x04000D8C RID: 3468
		[Header("State")]
		private bool AgentShouldBeActive;

		// Token: 0x04000D8D RID: 3469
		private float BaseSpeed;

		// Token: 0x04000D8E RID: 3470
		private float BaseAngularSpeed;

		// Token: 0x04000D8F RID: 3471
		private Vector3 LastRecordedPosition;

		// Token: 0x04000D90 RID: 3472
		private float PositionTime;

		// Token: 0x04000D91 RID: 3473
		private float StuckTime;

		// Token: 0x04000D92 RID: 3474
		private static readonly int Property = Animator.StringToHash("MovementSpeed");

		// Token: 0x04000D93 RID: 3475
		private static readonly int ShouldSit = Animator.StringToHash("ShouldSit");

		// Token: 0x04000D94 RID: 3476
		private static readonly int ShouldQueue = Animator.StringToHash("ShouldQueue");

		// Token: 0x020004E3 RID: 1251
		public class UpdateSystem : BurstIncrementalViewSystemBase<CustomerView.ViewData>
		{
			// Token: 0x06000E2D RID: 3629 RVA: 0x0003D1E0 File Offset: 0x0003B3E0
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<CustomerView.ViewData>.BurstContext bctx)
			{
				CustomerView.UpdateSystem.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CustomerView.UpdateSystem.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				if (!base.TryGetSingleton<SGameTime>(out CS$<>8__locals1.game_time))
				{
					return;
				}
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				CS$<>8__locals1.front_door = base.GetFrontDoor(true);
				ForEachLambdaJobDescription entities = base.Entities;
				CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000E2F RID: 3631 RVA: 0x0003D2E8 File Offset: 0x0003B4E8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = CustomerView.UpdateSystem.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x06000E30 RID: 3632 RVA: 0x0003D338 File Offset: 0x0003B538
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CCustomer>(),
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCustomerState>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000E31 RID: 3633 RVA: 0x0003D3BB File Offset: 0x0003B5BB
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000B5D$BurstDirectCall()
			{
				CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Initialize();
			}

			// Token: 0x04000D95 RID: 3477
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000D96 RID: 3478
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020004E5 RID: 1253
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000E34 RID: 3636 RVA: 0x0003D3D8 File Offset: 0x0003B5D8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CCustomer customer, in CCustomerState state)
				{
					bool flag = false;
					Vector3 vector = Vector3.zero;
					Vector3 vector2 = Vector3.zero;
					float num = 0.1f;
					CMoveToLocation cmoveToLocation;
					if (this.ctx.Require<CMoveToLocation>(entity, out cmoveToLocation))
					{
						flag = true;
						vector = cmoveToLocation;
						vector2 = cmoveToLocation.DesiredFacing;
						num = cmoveToLocation.StoppingDistance;
					}
					if (this.ctx.Has<CCustomerLeaving>(entity))
					{
						flag = true;
						vector = new Vector3(-30f, 0f, this.front_door.z);
						num = 0.1f;
					}
					this.bctx.ProposeUpdate(linked_view, new CustomerView.ViewData
					{
						Scale = customer.Scale,
						IsMoving = flag,
						MoveTarget = vector,
						DesiredFacing = vector2,
						StoppingDistance = num,
						IsPaused = this.game_time.IsPaused,
						State = (this.ctx.Has<CGoingToBuffet>(entity) ? CCustomerState.State.AtBuffet : state.CurrentState),
						Speed = customer.Speed,
						HasLeftoversBag = (this.ctx.Has<CCustomerHasLeftoversBag>(entity) && this.ctx.Has<CCustomerLeaving>(entity))
					}, 0);
				}

				// Token: 0x06000E35 RID: 3637 RVA: 0x0003D507 File Offset: 0x0003B707
				public void ReadFromDisplayClass(ref CustomerView.UpdateSystem.<>c__DisplayClass0_0 displayClass)
				{
					this.ctx = displayClass.ctx;
					this.front_door = displayClass.front_door;
					this.bctx = displayClass.bctx;
					this.game_time = displayClass.game_time;
				}

				// Token: 0x06000E36 RID: 3638 RVA: 0x0003D539 File Offset: 0x0003B739
				public void WriteToDisplayClass(ref CustomerView.UpdateSystem.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.ctx = this.ctx;
					displayClass.front_door = this.front_door;
					displayClass.bctx = this.bctx;
					displayClass.game_time = this.game_time;
				}

				// Token: 0x06000E37 RID: 3639 RVA: 0x0003D56C File Offset: 0x0003B76C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000E38 RID: 3640 RVA: 0x0003D5B0 File Offset: 0x0003B7B0
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_customer.For(i), runtimes.runtime_state.For(i));
					}
				}

				// Token: 0x06000E39 RID: 3641 RVA: 0x0003D641 File Offset: 0x0003B841
				public void ScheduleTimeInitialize(CustomerView.UpdateSystem componentSystem, ref CustomerView.UpdateSystem.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000E3A RID: 3642 RVA: 0x0003D659 File Offset: 0x0003B859
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000E3B RID: 3643 RVA: 0x0003D664 File Offset: 0x0003B864
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000D9B RID: 3483
				public EntityContext ctx;

				// Token: 0x04000D9C RID: 3484
				public Vector3 front_door;

				// Token: 0x04000D9D RID: 3485
				public BurstIncrementalViewSystemBase<CustomerView.ViewData>.BurstContext bctx;

				// Token: 0x04000D9E RID: 3486
				public SGameTime game_time;

				// Token: 0x04000D9F RID: 3487
				private CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000DA0 RID: 3488
				[NativeDisableUnsafePtrRestriction]
				private unsafe CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000DA1 RID: 3489
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000DA2 RID: 3490
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020004E6 RID: 1254
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000E3C RID: 3644 RVA: 0x0003D688 File Offset: 0x0003B888
					public void ScheduleTimeInitialize(CustomerView.UpdateSystem componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_customer.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_state.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000E3D RID: 3645 RVA: 0x0003D6D8 File Offset: 0x0003B8D8
					public CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_state = this.forParameter_state.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000DA3 RID: 3491
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000DA4 RID: 3492
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000DA5 RID: 3493
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000DA6 RID: 3494
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCustomer> forParameter_customer;

					// Token: 0x04000DA7 RID: 3495
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCustomerState> forParameter_state;

					// Token: 0x020004E7 RID: 1255
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000DA8 RID: 3496
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000DA9 RID: 3497
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000DAA RID: 3498
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000DAB RID: 3499
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CCustomer>.Runtime runtime_customer;

						// Token: 0x04000DAC RID: 3500
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CCustomerState>.Runtime runtime_state;
					}
				}

				// Token: 0x020004E8 RID: 1256
				// (Invoke) Token: 0x06000E3F RID: 3647
				public unsafe delegate void RunWithoutJobSystem_00000B5D$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020004E9 RID: 1257
				internal static class RunWithoutJobSystem_00000B5D$BurstDirectCall
				{
					// Token: 0x06000E42 RID: 3650 RVA: 0x0003D75E File Offset: 0x0003B95E
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Pointer == 0)
						{
							CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.DeferredCompilation, methodof(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Pointer;
					}

					// Token: 0x06000E43 RID: 3651 RVA: 0x0003D78C File Offset: 0x0003B98C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000E44 RID: 3652 RVA: 0x0003D7A4 File Offset: 0x0003B9A4
					public unsafe static void Constructor()
					{
						CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000E45 RID: 3653 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06000E46 RID: 3654 RVA: 0x0003D7B5 File Offset: 0x0003B9B5
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000B5D$BurstDirectCall()
					{
						CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.Constructor();
					}

					// Token: 0x06000E47 RID: 3655 RVA: 0x0003D7BC File Offset: 0x0003B9BC
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000B5D$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						CustomerView.UpdateSystem.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000DAD RID: 3501
					private static IntPtr Pointer;

					// Token: 0x04000DAE RID: 3502
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020004EA RID: 1258
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<CustomerView.ViewData>
		{
			// Token: 0x06000E48 RID: 3656 RVA: 0x0003D7F0 File Offset: 0x0003B9F0
			public bool IsChangedFrom(CustomerView.ViewData check)
			{
				return Math.Abs(this.Scale - check.Scale) > 0.01f || this.MoveTarget != check.MoveTarget || this.DesiredFacing != check.DesiredFacing || this.IsMoving != check.IsMoving || Math.Abs(this.StoppingDistance - check.StoppingDistance) > 0.01f || this.IsPaused != check.IsPaused || this.State != check.State || Math.Abs(this.Speed - check.Speed) > 0.01f || this.HasLeftoversBag != check.HasLeftoversBag;
			}

			// Token: 0x04000DAF RID: 3503
			[Key(0)]
			public float Scale;

			// Token: 0x04000DB0 RID: 3504
			[Key(1)]
			public Vector3 SerializableMoveTarget;

			// Token: 0x04000DB1 RID: 3505
			[Key(2)]
			public Vector3 SerializableDesiredFacing;

			// Token: 0x04000DB2 RID: 3506
			[Key(3)]
			public bool IsMoving;

			// Token: 0x04000DB3 RID: 3507
			[Key(4)]
			public float StoppingDistance;

			// Token: 0x04000DB4 RID: 3508
			[Key(5)]
			public bool IsPaused;

			// Token: 0x04000DB5 RID: 3509
			[Key(6)]
			public CCustomerState.State State;

			// Token: 0x04000DB6 RID: 3510
			[Key(7)]
			public float Speed;

			// Token: 0x04000DB7 RID: 3511
			[Key(8)]
			public Vector3 MoveTarget;

			// Token: 0x04000DB8 RID: 3512
			[Key(9)]
			public Vector3 DesiredFacing;

			// Token: 0x04000DB9 RID: 3513
			[FormerlySerializedAs("HasTakeawayBag")]
			[Key(10)]
			public bool HasLeftoversBag;
		}
	}
}
