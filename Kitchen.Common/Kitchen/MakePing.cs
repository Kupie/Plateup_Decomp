using System;
using Controllers;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003D7 RID: 983
	[UpdateInGroup(typeof(InteractionGroup))]
	public class MakePing : GenericSystemBase
	{
		// Token: 0x06000AE9 RID: 2793 RVA: 0x00030234 File Offset: 0x0002E434
		protected override void Initialise()
		{
			base.Initialise();
			this.PlayersWithoutBlockPing = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPlayer) }).None(new ComponentType[] { typeof(CBlockPing) }) });
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000302A8 File Offset: 0x0002E4A8
		protected override void OnUpdate()
		{
			MakePing.<>c__DisplayClass2_0 CS$<>8__locals1 = default(MakePing.<>c__DisplayClass2_0);
			base.EntityManager.AddComponent<CBlockPing>(this.PlayersWithoutBlockPing);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, new EntityCommandBuffer(Allocator.Temp));
			ForEachLambdaJobDescription entities = base.Entities;
			MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ctx.Playback();
			CS$<>8__locals1.ctx.Dispose();
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00030398 File Offset: 0x0002E598
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MakePing.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x000303BC File Offset: 0x0002E5BC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadOnly<CInputData>(),
				ComponentType.ReadOnly<CPlayerColour>(),
				ComponentType.ReadOnly<CAttemptingInteraction>(),
				ComponentType.ReadOnly<CBlockPing>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHideView>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009E7 RID: 2535
		private EntityQuery PlayersWithoutBlockPing;

		// Token: 0x040009E8 RID: 2536
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009E9 RID: 2537
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003D9 RID: 985
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000AF0 RID: 2800 RVA: 0x00030498 File Offset: 0x0002E698
			internal void OriginalLambdaBody(Entity e, in CPlayer player, in CInputData inputs, in CPlayerColour colour, in CAttemptingInteraction attempting_interaction, in CBlockPing ping_block)
			{
				CBlockPing cblockPing = ping_block;
				if (cblockPing.PreventPing)
				{
					return;
				}
				if (inputs.State.SecondaryAction2 != ButtonState.Released)
				{
					return;
				}
				Entity entity = this.ctx.CreateEntity();
				this.ctx.Set<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.Ping
				});
				this.ctx.Set<CPosition>(entity, new CPosition
				{
					Position = attempting_interaction.Location
				});
				this.ctx.Set<CLifetime>(entity, new CLifetime
				{
					RemainingLife = 1f
				});
				this.ctx.Set<CPlayerPing>(entity, new CPlayerPing
				{
					Colour = colour.Color
				});
			}

			// Token: 0x06000AF1 RID: 2801 RVA: 0x00030559 File Offset: 0x0002E759
			public void ReadFromDisplayClass(ref MakePing.<>c__DisplayClass2_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000AF2 RID: 2802 RVA: 0x00030567 File Offset: 0x0002E767
			public void WriteToDisplayClass(ref MakePing.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x00030588 File Offset: 0x0002E788
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CPlayer cplayer2;
				CPlayer cplayer = ptr.runtime_player.For(entity, out cplayer2);
				CInputData cinputData2;
				CInputData cinputData = ptr.runtime_inputs.For(entity, out cinputData2);
				CPlayerColour cplayerColour2;
				CPlayerColour cplayerColour = ptr.runtime_colour.For(entity, out cplayerColour2);
				CAttemptingInteraction cattemptingInteraction2;
				CAttemptingInteraction cattemptingInteraction = ptr.runtime_attempting_interaction.For(entity, out cattemptingInteraction2);
				CBlockPing cblockPing2;
				CBlockPing cblockPing = ptr.runtime_ping_block.For(entity, out cblockPing2);
				UnsafeUtility.AsRef<MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in cplayer, in cinputData, in cplayerColour, in cattemptingInteraction, in cblockPing);
			}

			// Token: 0x06000AF5 RID: 2805 RVA: 0x00030650 File Offset: 0x0002E850
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000AF6 RID: 2806 RVA: 0x00030699 File Offset: 0x0002E899
			public void ScheduleTimeInitialize(MakePing componentSystem, ref MakePing.<>c__DisplayClass2_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x040009EB RID: 2539
			public EntityContext ctx;

			// Token: 0x040009EC RID: 2540
			private MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009ED RID: 2541
			[NativeDisableUnsafePtrRestriction]
			private unsafe MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009EE RID: 2542
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020003DA RID: 986
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000AF7 RID: 2807 RVA: 0x000306A4 File Offset: 0x0002E8A4
				public void ScheduleTimeInitialize(MakePing componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_inputs.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_colour.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_attempting_interaction.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_ping_block.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AF8 RID: 2808 RVA: 0x00030700 File Offset: 0x0002E900
				public MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(MakePing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_player = this.forParameter_player.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_inputs = this.forParameter_inputs.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_colour = this.forParameter_colour.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_attempting_interaction = this.forParameter_attempting_interaction.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_ping_block = this.forParameter_ping_block.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x040009EF RID: 2543
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009F0 RID: 2544
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x040009F1 RID: 2545
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInputData> forParameter_inputs;

				// Token: 0x040009F2 RID: 2546
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayerColour> forParameter_colour;

				// Token: 0x040009F3 RID: 2547
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAttemptingInteraction> forParameter_attempting_interaction;

				// Token: 0x040009F4 RID: 2548
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CBlockPing> forParameter_ping_block;

				// Token: 0x020003DB RID: 987
				public struct Runtimes
				{
					// Token: 0x040009F5 RID: 2549
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x040009F6 RID: 2550
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x040009F7 RID: 2551
					public LambdaParameterValueProvider_IComponentData<CPlayer>.StructuralChangeRuntime runtime_player;

					// Token: 0x040009F8 RID: 2552
					public LambdaParameterValueProvider_IComponentData<CInputData>.StructuralChangeRuntime runtime_inputs;

					// Token: 0x040009F9 RID: 2553
					public LambdaParameterValueProvider_IComponentData<CPlayerColour>.StructuralChangeRuntime runtime_colour;

					// Token: 0x040009FA RID: 2554
					public LambdaParameterValueProvider_IComponentData<CAttemptingInteraction>.StructuralChangeRuntime runtime_attempting_interaction;

					// Token: 0x040009FB RID: 2555
					public LambdaParameterValueProvider_IComponentData<CBlockPing>.StructuralChangeRuntime runtime_ping_block;
				}
			}
		}
	}
}
