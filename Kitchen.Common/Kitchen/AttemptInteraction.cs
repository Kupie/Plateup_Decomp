using System;
using System.Runtime.CompilerServices;
using Controllers;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000116 RID: 278
	[UpdateInGroup(typeof(InteractionGroup), OrderFirst = true)]
	public class AttemptInteraction : GenericSystemBase
	{
		// Token: 0x060002FF RID: 767 RVA: 0x0000CEF4 File Offset: 0x0000B0F4
		protected override void Initialise()
		{
			base.Initialise();
			this.InteractivesQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CIsInteractive),
				typeof(CPosition)
			}).None(new ComponentType[]
			{
				typeof(CDemoLock),
				typeof(CHeldAppliance)
			}) });
			this.InteractivesQueryToClear = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CIsInteractive),
				typeof(CPosition),
				typeof(CAttemptingInteraction)
			}).None(new ComponentType[]
			{
				typeof(CDemoLock),
				typeof(CHeldAppliance)
			}) });
			QueryHelper queryHelper = new QueryHelper().Any(new ComponentType[]
			{
				typeof(CIsInteractive),
				typeof(CInteractionProxy)
			});
			this.ApplianceQuery = base.GetEntityQuery(new EntityQueryDesc[] { queryHelper });
			this.ApplianceQueryActedOnBy = base.GetEntityQuery(new EntityQueryDesc[] { queryHelper.All(new ComponentType[] { typeof(CBeingActedOnBy) }) });
			this.ApplianceQueryGrabbed = base.GetEntityQuery(new EntityQueryDesc[] { queryHelper.All(new ComponentType[] { typeof(CBeingGrabbed) }) });
			this.ApplianceQueryActed = base.GetEntityQuery(new EntityQueryDesc[] { queryHelper.All(new ComponentType[] { typeof(CBeingActedOn) }) });
			this.ApplianceQueryLooked = base.GetEntityQuery(new EntityQueryDesc[] { queryHelper.All(new ComponentType[] { typeof(CBeingLookedAt) }) });
			this.InputCaptures = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CCaptureInput) }).None(new ComponentType[] { typeof(CCapturePassthrough) }) });
			this.IsUserCaptured = new NativeHashSet<int>(10, Allocator.Persistent);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000D1EE File Offset: 0x0000B3EE
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.IsUserCaptured.Dispose();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000D204 File Offset: 0x0000B404
		protected override void OnUpdate()
		{
			AttemptInteraction.<>c__DisplayClass11_0 CS$<>8__locals1 = default(AttemptInteraction.<>c__DisplayClass11_0);
			CS$<>8__locals1.<>4__this = this;
			NativeArray<CCaptureInput> nativeArray = this.InputCaptures.ToComponentDataArray<CCaptureInput>(Allocator.Temp);
			this.IsUserCaptured.Clear();
			CS$<>8__locals1.all_users_captured = false;
			foreach (CCaptureInput ccaptureInput in nativeArray)
			{
				this.IsUserCaptured.Add(ccaptureInput.UserID);
				CS$<>8__locals1.all_users_captured = CS$<>8__locals1.all_users_captured || ccaptureInput.AllUsers;
			}
			nativeArray.Dispose();
			CS$<>8__locals1.is_user_captured = this.IsUserCaptured;
			base.EntityManager.RemoveComponent(this.ApplianceQueryGrabbed, typeof(CBeingGrabbed));
			base.EntityManager.RemoveComponent(this.ApplianceQueryActed, typeof(CBeingActedOn));
			base.EntityManager.RemoveComponent(this.ApplianceQueryLooked, typeof(CBeingLookedAt));
			base.EntityManager.RemoveComponent(this.InteractivesQueryToClear, typeof(CAttemptingInteraction));
			ForEachLambdaJobDescription entities = base.Entities;
			AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			if (!base.HasSingleton<SLayout>())
			{
				return;
			}
			if (base.Time.IsPaused)
			{
				return;
			}
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.interactives = this.InteractivesQuery.ToEntityArray(Allocator.TempJob);
				try
				{
					CS$<>8__locals1.interactive_priority = this.InteractivesQuery.ToComponentDataArray<CIsInteractive>(Allocator.TempJob);
					try
					{
						CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
						ForEachLambdaJobDescription entities2 = base.Entities;
						AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1);
						<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
						base.CompleteDependency();
						EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
						InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
						this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
						try
						{
							InternalCompilerInterface.RunJobChunk<AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst);
						}
						finally
						{
							this.<>OnUpdate_LambdaJob1_profilerMarker.End();
						}
						<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
						CS$<>8__locals1.ecb.Playback(base.EntityManager);
					}
					finally
					{
						((IDisposable)CS$<>8__locals1.interactive_priority).Dispose();
					}
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.interactives).Dispose();
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ecb).Dispose();
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000D61C File Offset: 0x0000B81C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttemptInteraction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = AttemptInteraction.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000D698 File Offset: 0x0000B898
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CBeingActedOnBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000D6FC File Offset: 0x0000B8FC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CInputData>(),
				ComponentType.ReadOnly<CIsInteractor>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CPlayer>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000D78F File Offset: 0x0000B98F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000273$BurstDirectCall()
		{
			AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Initialize();
		}

		// Token: 0x040002C7 RID: 711
		private EntityQuery InteractivesQuery;

		// Token: 0x040002C8 RID: 712
		private EntityQuery InteractivesQueryToClear;

		// Token: 0x040002C9 RID: 713
		private EntityQuery ApplianceQuery;

		// Token: 0x040002CA RID: 714
		private EntityQuery ApplianceQueryActedOnBy;

		// Token: 0x040002CB RID: 715
		private EntityQuery ApplianceQueryGrabbed;

		// Token: 0x040002CC RID: 716
		private EntityQuery ApplianceQueryActed;

		// Token: 0x040002CD RID: 717
		private EntityQuery ApplianceQueryLooked;

		// Token: 0x040002CE RID: 718
		private EntityQuery InputCaptures;

		// Token: 0x040002CF RID: 719
		private NativeHashSet<int> IsUserCaptured;

		// Token: 0x040002D0 RID: 720
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002D1 RID: 721
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040002D2 RID: 722
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040002D3 RID: 723
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000119 RID: 281
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600030C RID: 780 RVA: 0x0000D7B6 File Offset: 0x0000B9B6
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CBeingActedOnBy> acted_on_by)
			{
				acted_on_by.Clear();
			}

			// Token: 0x0600030D RID: 781 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600030E RID: 782 RVA: 0x0000D804 File Offset: 0x0000BA04
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer = runtimes.runtime_acted_on_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x0600030F RID: 783 RVA: 0x0000D870 File Offset: 0x0000BA70
			public void ScheduleTimeInitialize(AttemptInteraction componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000310 RID: 784 RVA: 0x0000D881 File Offset: 0x0000BA81
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000311 RID: 785 RVA: 0x0000D88C File Offset: 0x0000BA8C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002DD RID: 733
			private AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002DE RID: 734
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002DF RID: 735
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002E0 RID: 736
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200011A RID: 282
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000312 RID: 786 RVA: 0x0000D8AD File Offset: 0x0000BAAD
				public void ScheduleTimeInitialize(AttemptInteraction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_acted_on_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000313 RID: 787 RVA: 0x0000D8CC File Offset: 0x0000BACC
				public AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_acted_on_by = this.forParameter_acted_on_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002E1 RID: 737
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002E2 RID: 738
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy> forParameter_acted_on_by;

				// Token: 0x0200011B RID: 283
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002E3 RID: 739
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002E4 RID: 740
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy>.Runtime runtime_acted_on_by;
				}
			}

			// Token: 0x0200011C RID: 284
			// (Invoke) Token: 0x06000315 RID: 789
			public unsafe delegate void RunWithoutJobSystem_00000273$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200011D RID: 285
			internal static class RunWithoutJobSystem_00000273$BurstDirectCall
			{
				// Token: 0x06000318 RID: 792 RVA: 0x0000D911 File Offset: 0x0000BB11
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Pointer == 0)
					{
						AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.DeferredCompilation, methodof(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Pointer;
				}

				// Token: 0x06000319 RID: 793 RVA: 0x0000D940 File Offset: 0x0000BB40
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600031A RID: 794 RVA: 0x0000D958 File Offset: 0x0000BB58
				public unsafe static void Constructor()
				{
					AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600031B RID: 795 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x0600031C RID: 796 RVA: 0x0000D969 File Offset: 0x0000BB69
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000273$BurstDirectCall()
				{
					AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.Constructor();
				}

				// Token: 0x0600031D RID: 797 RVA: 0x0000D970 File Offset: 0x0000BB70
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000273$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002E5 RID: 741
				private static IntPtr Pointer;

				// Token: 0x040002E6 RID: 742
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200011E RID: 286
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600031E RID: 798 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
			internal void OriginalLambdaBody(Entity e, int entityInQueryIndex, ref CInputData input, in CIsInteractor interactor, in CPosition player_position, in CPlayer player)
			{
				if (this.all_users_captured || this.is_user_captured.Contains(player.ID))
				{
					input.IsCaptured = true;
					return;
				}
				input.IsCaptured = false;
				InteractionType interactionType = InteractionType.Look;
				bool flag = false;
				if (input.State.GrabAction == ButtonState.Pressed)
				{
					interactionType = InteractionType.Grab;
				}
				else if (input.State.InteractAction == ButtonState.Pressed || input.State.InteractAction == ButtonState.Held)
				{
					interactionType = InteractionType.Act;
					flag = input.State.InteractAction == ButtonState.Held;
				}
				else if (input.State.SecondaryAction2 == ButtonState.Pressed)
				{
					interactionType = InteractionType.Notify;
				}
				float3 @float = math.normalizesafe(new float3(input.State.Movement.x, 0f, input.State.Movement.y), math.mul(player_position.Rotation, new float3(0f, 0f, 1f)));
				float3 float2 = new float3(player_position.Position) + @float * interactor.InteractionOffset;
				float num = interactor.InteractionRadius;
				if (!this.<>4__this.TileManager.CanReach(player_position, float2, false))
				{
					float2 = new float3(player_position.Position) + @float * interactor.InteractionOffset * 0.25f;
					num *= 0.25f;
				}
				float num2 = num;
				Entity entity = default(Entity);
				bool flag2 = false;
				int length = this.interactives.Length;
				for (int i = 0; i < length; i++)
				{
					Entity entity2 = this.interactives[i];
					CPosition cposition;
					if (this.ctx.Require<CPosition>(entity2, out cposition))
					{
						Vector3 vector = cposition.Position - player_position.Position;
						float num3 = (cposition.Position - float2).magnitude;
						if (vector.magnitude < 0.3f)
						{
							num3 = num2 * 0.9f;
							CAppliance cappliance;
							if (this.ctx.Require<CAppliance>(entity2, out cappliance))
							{
								float num4 = num3;
								float num5;
								switch (cappliance.Layer)
								{
								case OccupancyLayer.Default:
									num5 = 0f;
									break;
								case OccupancyLayer.Wall:
									num5 = 0.02f;
									break;
								case OccupancyLayer.Floor:
									num5 = 0.01f;
									break;
								case OccupancyLayer.Ceiling:
									num5 = 0.03f;
									break;
								default:
									num5 = 0.04f;
									break;
								}
								num3 = num4 + num5;
							}
							if (num3 > num)
							{
								goto IL_02D2;
							}
						}
						else if (num3 >= num + 0.01f || !this.<>4__this.TileManager.CanReach(player_position, cposition, false) || (num3 > num - 0.05f && flag2 && this.interactive_priority[i].IsLowPriority))
						{
							goto IL_02D2;
						}
						entity = entity2;
						num = num3;
						flag2 = !this.interactive_priority[i].IsLowPriority;
					}
					IL_02D2:;
				}
				if (!(entity != default(Entity)))
				{
					this.ecb.AddComponent<CAttemptingInteraction>(e, new CAttemptingInteraction
					{
						Mode = interactor.Mode,
						IsHeld = flag,
						Type = interactionType,
						Location = float2
					});
					return;
				}
				CInteractionProxy cinteractionProxy;
				if (!this.ctx.Has<CIsOnFire>(entity) && this.ctx.Require<CInteractionProxy>(entity, out cinteractionProxy) && cinteractionProxy.IsActive)
				{
					entity = cinteractionProxy.Target;
				}
				this.ecb.AddComponent<CAttemptingInteraction>(e, new CAttemptingInteraction
				{
					Mode = interactor.Mode,
					IsHeld = flag,
					Target = entity,
					Type = interactionType,
					Location = float2
				});
				if (interactionType == InteractionType.Act)
				{
					this.ecb.AddComponent<CBeingActedOn>(entity, default(CBeingActedOn));
					if (!this.<>4__this.HasBuffer<CBeingActedOnBy>(entity))
					{
						this.ecb.AddBuffer<CBeingActedOnBy>(entity);
					}
					this.ecb.AppendToBuffer<CBeingActedOnBy>(entity, new CBeingActedOnBy
					{
						Interactor = e
					});
					return;
				}
				if (interactionType == InteractionType.Grab)
				{
					this.ecb.AddComponent<CBeingGrabbed>(entity, new CBeingGrabbed
					{
						Interactor = e
					});
					return;
				}
				this.ecb.AddComponent<CBeingLookedAt>(entity, new CBeingLookedAt
				{
					Interactor = e
				});
			}

			// Token: 0x0600031F RID: 799 RVA: 0x0000DE04 File Offset: 0x0000C004
			public void ReadFromDisplayClass(ref AttemptInteraction.<>c__DisplayClass11_0 displayClass)
			{
				this.all_users_captured = displayClass.all_users_captured;
				this.is_user_captured = displayClass.is_user_captured;
				this.<>4__this = displayClass.<>4__this;
				this.interactives = displayClass.interactives;
				this.ctx = displayClass.ctx;
				this.interactive_priority = displayClass.interactive_priority;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000320 RID: 800 RVA: 0x0000DE68 File Offset: 0x0000C068
			public void WriteToDisplayClass(ref AttemptInteraction.<>c__DisplayClass11_0 displayClass)
			{
				displayClass.all_users_captured = this.all_users_captured;
				displayClass.is_user_captured = this.is_user_captured;
				displayClass.<>4__this = this.<>4__this;
				displayClass.interactives = this.interactives;
				displayClass.ctx = this.ctx;
				displayClass.interactive_priority = this.interactive_priority;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000321 RID: 801 RVA: 0x0000DECC File Offset: 0x0000C0CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000322 RID: 802 RVA: 0x0000DF10 File Offset: 0x0000C110
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_input.For(i), runtimes.runtime_interactor.For(i), runtimes.runtime_player_position.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000323 RID: 803 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
			public void ScheduleTimeInitialize(AttemptInteraction componentSystem, ref AttemptInteraction.<>c__DisplayClass11_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000324 RID: 804 RVA: 0x0000DFC8 File Offset: 0x0000C1C8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002E7 RID: 743
			public bool all_users_captured;

			// Token: 0x040002E8 RID: 744
			public NativeHashSet<int> is_user_captured;

			// Token: 0x040002E9 RID: 745
			public AttemptInteraction <>4__this;

			// Token: 0x040002EA RID: 746
			public NativeArray<Entity> interactives;

			// Token: 0x040002EB RID: 747
			public EntityContext ctx;

			// Token: 0x040002EC RID: 748
			public NativeArray<CIsInteractive> interactive_priority;

			// Token: 0x040002ED RID: 749
			public EntityCommandBuffer ecb;

			// Token: 0x040002EE RID: 750
			private AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002EF RID: 751
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002F0 RID: 752
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200011F RID: 287
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000325 RID: 805 RVA: 0x0000DFEC File Offset: 0x0000C1EC
				public void ScheduleTimeInitialize(AttemptInteraction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_input.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_interactor.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player_position.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000326 RID: 806 RVA: 0x0000E048 File Offset: 0x0000C248
				public AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttemptInteraction.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_input = this.forParameter_input.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interactor = this.forParameter_interactor.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player_position = this.forParameter_player_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002F1 RID: 753
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002F2 RID: 754
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x040002F3 RID: 755
				private LambdaParameterValueProvider_IComponentData<CInputData> forParameter_input;

				// Token: 0x040002F4 RID: 756
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CIsInteractor> forParameter_interactor;

				// Token: 0x040002F5 RID: 757
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_player_position;

				// Token: 0x040002F6 RID: 758
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x02000120 RID: 288
				public struct Runtimes
				{
					// Token: 0x040002F7 RID: 759
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002F8 RID: 760
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x040002F9 RID: 761
					public LambdaParameterValueProvider_IComponentData<CInputData>.Runtime runtime_input;

					// Token: 0x040002FA RID: 762
					public LambdaParameterValueProvider_IComponentData<CIsInteractor>.Runtime runtime_interactor;

					// Token: 0x040002FB RID: 763
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_player_position;

					// Token: 0x040002FC RID: 764
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
