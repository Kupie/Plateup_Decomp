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
	// Token: 0x02000111 RID: 273
	[UpdateInGroup(typeof(InteractionGroup), OrderFirst = true)]
	[UpdateAfter(typeof(AttemptInteraction))]
	public class AttemptAutomatedInteraction : GenericSystemBase
	{
		// Token: 0x060002EF RID: 751 RVA: 0x0000C983 File Offset: 0x0000AB83
		protected override void Initialise()
		{
			base.Initialise();
			this.InteractivesQuery = base.GetEntityQuery(new ComponentType[] { typeof(CAutomatedInteractor) });
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		protected override void OnUpdate()
		{
			AttemptAutomatedInteraction.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AttemptAutomatedInteraction.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			base.EntityManager.RemoveComponent(this.InteractivesQuery, typeof(CAttemptingInteraction));
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ecb.Playback(base.EntityManager);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ecb).Dispose();
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttemptAutomatedInteraction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000CB0C File Offset: 0x0000AD0C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAutomatedInteractor>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDisableAutomation>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002B5 RID: 693
		private EntityQuery InteractivesQuery;

		// Token: 0x040002B6 RID: 694
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002B7 RID: 695
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000113 RID: 275
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002F6 RID: 758 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
			internal void OriginalLambdaBody(Entity e, int entityInQueryIndex, in CAutomatedInteractor auto, in CPosition position)
			{
				CAutomatedInteractorRandomActiveInterval cautomatedInteractorRandomActiveInterval;
				if (this.<>4__this.Require<CAutomatedInteractorRandomActiveInterval>(e, out cautomatedInteractorRandomActiveInterval) && !cautomatedInteractorRandomActiveInterval.Active)
				{
					return;
				}
				Vector3 forwardPosition = position.ForwardPosition;
				Entity occupant = this.<>4__this.TileManager.GetOccupant(forwardPosition, OccupancyLayer.Default);
				if (!this.<>4__this.TileManager.CanReach(position, forwardPosition, false))
				{
					return;
				}
				if (occupant == default(Entity))
				{
					return;
				}
				this.ecb.AddComponent<CAttemptingInteraction>(e, new CAttemptingInteraction
				{
					Target = occupant,
					Type = auto.Type,
					IsHeld = auto.IsHeld,
					Location = forwardPosition,
					Mode = InteractionMode.Items,
					TransferOnly = auto.TransferOnly
				});
				if (auto.Type == InteractionType.Act)
				{
					if (!this.<>4__this.Has<CBeingActedOn>(occupant))
					{
						this.ecb.AddComponent<CBeingActedOn>(occupant);
					}
					if (this.<>4__this.HasBuffer<CBeingActedOnBy>(occupant))
					{
						this.ecb.AppendToBuffer<CBeingActedOnBy>(occupant, new CBeingActedOnBy
						{
							Interactor = e,
							IsTransferOnly = auto.TransferOnly
						});
						return;
					}
				}
				else if (!this.<>4__this.Has<CBeingGrabbed>(occupant))
				{
					this.ecb.AddComponent<CBeingGrabbed>(occupant, new CBeingGrabbed
					{
						Interactor = e
					});
				}
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000CD14 File Offset: 0x0000AF14
			public void ReadFromDisplayClass(ref AttemptAutomatedInteraction.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000CD2E File Offset: 0x0000AF2E
			public void WriteToDisplayClass(ref AttemptAutomatedInteraction.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x0000CD48 File Offset: 0x0000AF48
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000CD8C File Offset: 0x0000AF8C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_auto.For(i), runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0000CE0E File Offset: 0x0000B00E
			public void ScheduleTimeInitialize(AttemptAutomatedInteraction componentSystem, ref AttemptAutomatedInteraction.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0000CE28 File Offset: 0x0000B028
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002BA RID: 698
			public AttemptAutomatedInteraction <>4__this;

			// Token: 0x040002BB RID: 699
			public EntityCommandBuffer ecb;

			// Token: 0x040002BC RID: 700
			private AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002BD RID: 701
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002BE RID: 702
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000114 RID: 276
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002FD RID: 765 RVA: 0x0000CE49 File Offset: 0x0000B049
				public void ScheduleTimeInitialize(AttemptAutomatedInteraction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_auto.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002FE RID: 766 RVA: 0x0000CE80 File Offset: 0x0000B080
				public AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttemptAutomatedInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_auto = this.forParameter_auto.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002BF RID: 703
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002C0 RID: 704
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x040002C1 RID: 705
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAutomatedInteractor> forParameter_auto;

				// Token: 0x040002C2 RID: 706
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x02000115 RID: 277
				public struct Runtimes
				{
					// Token: 0x040002C3 RID: 707
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002C4 RID: 708
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x040002C5 RID: 709
					public LambdaParameterValueProvider_IComponentData<CAutomatedInteractor>.Runtime runtime_auto;

					// Token: 0x040002C6 RID: 710
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
