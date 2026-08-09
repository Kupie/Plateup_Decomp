using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200006F RID: 111
	public class ManageApplianceGhosts : GameSystemBase
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00007FD4 File Offset: 0x000061D4
		protected override void OnUpdate()
		{
			ManageApplianceGhosts.<>c__DisplayClass1_0 CS$<>8__locals1 = default(ManageApplianceGhosts.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			base.ShouldRunSystem();
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.em = base.EntityManager;
			CS$<>8__locals1.bounds = base.Bounds;
			Vector3 frontDoor = base.GetFrontDoor(false);
			this.ReservedTilesCache.Clear();
			base.GetReservedTiles(this.ReservedTilesCache);
			this.ReservedTilesCache.Add(base.GetFrontDoor(false));
			this.ReservedTilesCache.Add(base.GetFrontDoor(true));
			CS$<>8__locals1.bounds.Encapsulate(frontDoor + new Vector3(0f, 0f, -2f));
			CS$<>8__locals1.bounds.Expand(0.5f);
			ForEachLambdaJobDescription entities = base.Entities;
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.default_archetype = this.DefaultArchetype;
			ForEachLambdaJobDescription entities2 = base.Entities;
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008224 File Offset: 0x00006424
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManageApplianceGhosts.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = ManageApplianceGhosts.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000082A0 File Offset: 0x000064A0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CApplianceGhost>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00008304 File Offset: 0x00006504
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAttemptingInteraction>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008377 File Offset: 0x00006577
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000011F$BurstDirectCall()
		{
			ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Initialize();
		}

		// Token: 0x040000F5 RID: 245
		protected List<Vector3> ReservedTilesCache = new List<Vector3>();

		// Token: 0x040000F6 RID: 246
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000F7 RID: 247
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040000F8 RID: 248
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040000F9 RID: 249
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000071 RID: 113
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600016E RID: 366 RVA: 0x00008392 File Offset: 0x00006592
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CApplianceGhost ghost)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(ghost.FromPlayer))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x0600016F RID: 367 RVA: 0x000083B4 File Offset: 0x000065B4
			public void ReadFromDisplayClass(ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000083C2 File Offset: 0x000065C2
			public void WriteToDisplayClass(ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000171 RID: 369 RVA: 0x000083D0 File Offset: 0x000065D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000172 RID: 370 RVA: 0x00008414 File Offset: 0x00006614
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_ghost.For(i));
				}
			}

			// Token: 0x06000173 RID: 371 RVA: 0x00008478 File Offset: 0x00006678
			public void ScheduleTimeInitialize(ManageApplianceGhosts componentSystem, ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x06000174 RID: 372 RVA: 0x0000849D File Offset: 0x0000669D
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000175 RID: 373 RVA: 0x000084A8 File Offset: 0x000066A8
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000FF RID: 255
			public EntityCommandBuffer ecb;

			// Token: 0x04000100 RID: 256
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x04000101 RID: 257
			private ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000102 RID: 258
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000103 RID: 259
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000104 RID: 260
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000072 RID: 114
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000176 RID: 374 RVA: 0x000084C9 File Offset: 0x000066C9
				public void ScheduleTimeInitialize(ManageApplianceGhosts componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_ghost.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000177 RID: 375 RVA: 0x000084E8 File Offset: 0x000066E8
				public ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_ghost = this.forParameter_ghost.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000105 RID: 261
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000106 RID: 262
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceGhost> forParameter_ghost;

				// Token: 0x02000073 RID: 115
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000107 RID: 263
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000108 RID: 264
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceGhost>.Runtime runtime_ghost;
				}
			}

			// Token: 0x02000074 RID: 116
			// (Invoke) Token: 0x06000179 RID: 377
			public unsafe delegate void RunWithoutJobSystem_0000011F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000075 RID: 117
			internal static class RunWithoutJobSystem_0000011F$BurstDirectCall
			{
				// Token: 0x0600017C RID: 380 RVA: 0x0000852D File Offset: 0x0000672D
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Pointer == 0)
					{
						ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.DeferredCompilation, methodof(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Pointer;
				}

				// Token: 0x0600017D RID: 381 RVA: 0x0000855C File Offset: 0x0000675C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600017E RID: 382 RVA: 0x00008574 File Offset: 0x00006774
				public unsafe static void Constructor()
				{
					ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600017F RID: 383 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000180 RID: 384 RVA: 0x00008585 File Offset: 0x00006785
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000011F$BurstDirectCall()
				{
					ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000181 RID: 385 RVA: 0x0000858C File Offset: 0x0000678C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000011F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000109 RID: 265
				private static IntPtr Pointer;

				// Token: 0x0400010A RID: 266
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000076 RID: 118
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000182 RID: 386 RVA: 0x000085C0 File Offset: 0x000067C0
			internal void OriginalLambdaBody(Entity player, ref CAttemptingInteraction interact, in CPosition pos)
			{
				bool flag = false;
				bool flag2 = this._ComponentDataFromEntity_CHasApplianceGhost_0.HasComponent(player);
				bool flag3 = false;
				int num = 0;
				bool flag4 = false;
				Quaternion quaternion = Quaternion.identity;
				CItemHolder citemHolder;
				if (this.em.RequireComponent(player, out citemHolder) && citemHolder.HeldItem != default(Entity))
				{
					Entity heldItem = citemHolder.HeldItem;
					CAppliance cappliance;
					if (this.em.RequireComponent(heldItem, out cappliance))
					{
						flag = true;
						CApplianceBlueprint capplianceBlueprint;
						if (this.em.RequireComponent(heldItem, out capplianceBlueprint))
						{
							num = capplianceBlueprint.Appliance;
							flag4 = true;
						}
						else
						{
							num = cappliance.ID;
						}
						bool flag5 = false;
						using (List<Vector3>.Enumerator enumerator = this.<>4__this.ReservedTilesCache.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current.IsSameTile(interact.Location))
								{
									flag5 = true;
									break;
								}
							}
						}
						if (flag5 || !this.bounds.Contains(interact.Location))
						{
							flag3 = false;
						}
						else
						{
							Entity occupant = this.<>4__this.TileManager.GetOccupant(interact.Location, cappliance.Layer);
							flag3 = occupant == default(Entity) || this._ComponentDataFromEntity_CAllowPlacingOver_1.HasComponent(occupant);
							bool flag6 = false;
							CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(interact.Location);
							foreach (Orientation orientation in OrientationHelpers.PreferredRotations)
							{
								Vector3 vector = orientation.ToOffset();
								if (this.<>4__this.TileManager.GetRoom(interact.Location + vector) != tile.RoomID)
								{
									flag6 = !tile.CanReach(orientation);
									quaternion = orientation.ToRotation();
									break;
								}
							}
							bool flag7 = tile.RoomID == 0;
							if (flag7 && this._ComponentDataFromEntity_CUnsellableAppliance_2.HasComponent(heldItem))
							{
								flag3 = false;
							}
							if (!flag7 && this._ComponentDataFromEntity_CMustHaveWall_3.HasComponent(heldItem) && !flag6)
							{
								flag3 = false;
							}
						}
					}
				}
				CPosition cposition = default(CPosition);
				if (flag)
				{
					flag &= this.<>4__this.TileManager.CanReach(pos, interact.Location, false);
					cposition = new CPosition(new Vector3(Mathf.Round(interact.Location.x), 0f, Mathf.Round(interact.Location.z)), quaternion);
				}
				if (flag && !flag2)
				{
					Entity entity = this.ecb.CreateEntity(this.default_archetype);
					this.ecb.AddComponent<CPosition>(entity, cposition);
					this.ecb.AddComponent<CApplianceGhost>(entity, new CApplianceGhost
					{
						ID = num,
						IsSale = flag4,
						IsHappy = flag3,
						FromPlayer = player
					});
					this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
					{
						Type = ViewType.ApplianceGhost
					});
					this.ecb.AddComponent<CHasApplianceGhost>(player, new CHasApplianceGhost
					{
						Ghost = entity
					});
					return;
				}
				if (flag2 && !flag)
				{
					this.ecb.DestroyEntity(this._ComponentDataFromEntity_CHasApplianceGhost_0[player].Ghost);
					this.ecb.RemoveComponent<CHasApplianceGhost>(player);
					return;
				}
				if (flag2)
				{
					Entity ghost = this._ComponentDataFromEntity_CHasApplianceGhost_0[player].Ghost;
					this.ecb.SetComponent<CPosition>(ghost, cposition);
					this.ecb.AddComponent<CApplianceGhost>(ghost, new CApplianceGhost
					{
						ID = num,
						IsSale = flag4,
						IsHappy = flag3,
						FromPlayer = player
					});
				}
			}

			// Token: 0x06000183 RID: 387 RVA: 0x0000898C File Offset: 0x00006B8C
			public void ReadFromDisplayClass(ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				this.em = displayClass.em;
				this.<>4__this = displayClass.<>4__this;
				this.bounds = displayClass.bounds;
				this.ecb = displayClass.ecb;
				this.default_archetype = displayClass.default_archetype;
			}

			// Token: 0x06000184 RID: 388 RVA: 0x000089CA File Offset: 0x00006BCA
			public void WriteToDisplayClass(ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.em = this.em;
				displayClass.<>4__this = this.<>4__this;
				displayClass.bounds = this.bounds;
				displayClass.ecb = this.ecb;
				displayClass.default_archetype = this.default_archetype;
			}

			// Token: 0x06000185 RID: 389 RVA: 0x00008A08 File Offset: 0x00006C08
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000186 RID: 390 RVA: 0x00008A4C File Offset: 0x00006C4C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_player.For(i), runtimes.runtime_interact.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000187 RID: 391 RVA: 0x00008AC0 File Offset: 0x00006CC0
			public void ScheduleTimeInitialize(ManageApplianceGhosts componentSystem, ref ManageApplianceGhosts.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CHasApplianceGhost_0 = componentSystem.GetComponentDataFromEntity<CHasApplianceGhost>(true);
				this._ComponentDataFromEntity_CAllowPlacingOver_1 = componentSystem.GetComponentDataFromEntity<CAllowPlacingOver>(true);
				this._ComponentDataFromEntity_CUnsellableAppliance_2 = componentSystem.GetComponentDataFromEntity<CUnsellableAppliance>(true);
				this._ComponentDataFromEntity_CMustHaveWall_3 = componentSystem.GetComponentDataFromEntity<CMustHaveWall>(true);
			}

			// Token: 0x06000188 RID: 392 RVA: 0x00008B18 File Offset: 0x00006D18
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400010B RID: 267
			public EntityManager em;

			// Token: 0x0400010C RID: 268
			public ManageApplianceGhosts <>4__this;

			// Token: 0x0400010D RID: 269
			public Bounds bounds;

			// Token: 0x0400010E RID: 270
			public EntityCommandBuffer ecb;

			// Token: 0x0400010F RID: 271
			public EntityArchetype default_archetype;

			// Token: 0x04000110 RID: 272
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHasApplianceGhost> _ComponentDataFromEntity_CHasApplianceGhost_0;

			// Token: 0x04000111 RID: 273
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAllowPlacingOver> _ComponentDataFromEntity_CAllowPlacingOver_1;

			// Token: 0x04000112 RID: 274
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CUnsellableAppliance> _ComponentDataFromEntity_CUnsellableAppliance_2;

			// Token: 0x04000113 RID: 275
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CMustHaveWall> _ComponentDataFromEntity_CMustHaveWall_3;

			// Token: 0x04000114 RID: 276
			private ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000115 RID: 277
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000116 RID: 278
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000077 RID: 119
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000189 RID: 393 RVA: 0x00008B39 File Offset: 0x00006D39
				public void ScheduleTimeInitialize(ManageApplianceGhosts componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interact.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600018A RID: 394 RVA: 0x00008B64 File Offset: 0x00006D64
				public ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageApplianceGhosts.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interact = this.forParameter_interact.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000117 RID: 279
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000118 RID: 280
				private LambdaParameterValueProvider_IComponentData<CAttemptingInteraction> forParameter_interact;

				// Token: 0x04000119 RID: 281
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000078 RID: 120
				public struct Runtimes
				{
					// Token: 0x0400011A RID: 282
					public LambdaParameterValueProvider_Entity.Runtime runtime_player;

					// Token: 0x0400011B RID: 283
					public LambdaParameterValueProvider_IComponentData<CAttemptingInteraction>.Runtime runtime_interact;

					// Token: 0x0400011C RID: 284
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
