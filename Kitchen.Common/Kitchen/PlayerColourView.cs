using System;
using System.Runtime.InteropServices;
using MessagePack;
using Platforms;
using Shapes;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200040A RID: 1034
	[Serializable]
	public class PlayerColourView : UpdatableObjectView<PlayerColourView.ViewData>
	{
		// Token: 0x06000B96 RID: 2966 RVA: 0x00034608 File Offset: 0x00032808
		protected override void UpdateData(PlayerColourView.ViewData view_data)
		{
			this.Player = view_data.PlayerID;
			if (this.PromptSwapper != null)
			{
				this.PromptSwapper.TargetPlayerIndex = this.Player;
			}
			if (this.Mirror != null)
			{
				this.Mirror.SetActive(true);
			}
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003465C File Offset: 0x0003285C
		public void Update()
		{
			PlayerInfo playerInfo = Players.Main.Get(this.Player);
			bool flag = this.Player != 0 && !playerInfo.IsJoining;
			if (!this.ShowAlways && this.Container != null)
			{
				this.Container.SetActive(flag != this.ShowOnInactive);
			}
			if (this.Renderer != null)
			{
				base.RegisterDisposable<Material>(this.Renderer.material).SetColor(PlayerColourView.Color0, playerInfo.Profile.Colour);
			}
			if (this.JoinBar != null)
			{
				this.JoinBar.enabled = playerInfo.JoinProgress > 0f;
				this.JoinBar.Width = Mathf.Clamp01(playerInfo.JoinProgress);
			}
			if (this.JoinMessage != null)
			{
				this.JoinMessage.text = base.Localisation["JOIN_PROMPT"];
			}
			if (this.ProfileLabel != null)
			{
				this.ProfileLabel.text = base.Localisation["SELECT_PROFILE_PROMPT"];
				this.ProfileLabel.gameObject.SetActive(PlatformSettings.UseAdvancedProfilesMode);
			}
		}

		// Token: 0x04000AAC RID: 2732
		[SerializeField]
		[Header("Configuration")]
		private bool ShowAlways = true;

		// Token: 0x04000AAD RID: 2733
		[SerializeField]
		private bool ShowOnInactive;

		// Token: 0x04000AAE RID: 2734
		[SerializeField]
		[Header("References")]
		private Renderer Renderer;

		// Token: 0x04000AAF RID: 2735
		[SerializeField]
		private TextMeshPro ProfileLabel;

		// Token: 0x04000AB0 RID: 2736
		[SerializeField]
		private GameObject Container;

		// Token: 0x04000AB1 RID: 2737
		[SerializeField]
		private Rectangle JoinBar;

		// Token: 0x04000AB2 RID: 2738
		[SerializeField]
		private TextMeshPro JoinMessage;

		// Token: 0x04000AB3 RID: 2739
		[SerializeField]
		private SwapOutDefaultButtonPrompt PromptSwapper;

		// Token: 0x04000AB4 RID: 2740
		[SerializeField]
		private Mirror Mirror;

		// Token: 0x04000AB5 RID: 2741
		[Header("State")]
		private int Player;

		// Token: 0x04000AB6 RID: 2742
		private static readonly int Color0 = Shader.PropertyToID("_Color0");

		// Token: 0x0200040B RID: 1035
		public class UpdateView : IncrementalViewSystemBase<PlayerColourView.ViewData>
		{
			// Token: 0x06000B9A RID: 2970 RVA: 0x000347B4 File Offset: 0x000329B4
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000B9D RID: 2973 RVA: 0x0003488B File Offset: 0x00032A8B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlayerColourView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000B9E RID: 2974 RVA: 0x000348C0 File Offset: 0x00032AC0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CColourByOwner>(),
					ComponentType.ReadOnly<COwnedByPlayer>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000AB7 RID: 2743
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000AB8 RID: 2744
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200040C RID: 1036
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000B9F RID: 2975 RVA: 0x00034943 File Offset: 0x00032B43
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView linked_view, [In] ref COwnedByPlayer player)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in linked_view, in player);
				}

				// Token: 0x06000BA0 RID: 2976 RVA: 0x0003495C File Offset: 0x00032B5C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000BA1 RID: 2977 RVA: 0x000349A0 File Offset: 0x00032BA0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_player.For(i));
					}
				}

				// Token: 0x06000BA2 RID: 2978 RVA: 0x00034A13 File Offset: 0x00032C13
				public void ScheduleTimeInitialize(PlayerColourView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000BA3 RID: 2979 RVA: 0x00034A2C File Offset: 0x00032C2C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000AB9 RID: 2745
				public PlayerColourView.UpdateView hostInstance;

				// Token: 0x04000ABA RID: 2746
				private PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000ABB RID: 2747
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000ABC RID: 2748
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200040D RID: 1037
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000BA4 RID: 2980 RVA: 0x00034A4D File Offset: 0x00032C4D
					public void ScheduleTimeInitialize(PlayerColourView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000BA5 RID: 2981 RVA: 0x00034A78 File Offset: 0x00032C78
					public PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlayerColourView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000ABD RID: 2749
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000ABE RID: 2750
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000ABF RID: 2751
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<COwnedByPlayer> forParameter_player;

					// Token: 0x0200040E RID: 1038
					public struct Runtimes
					{
						// Token: 0x04000AC0 RID: 2752
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000AC1 RID: 2753
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000AC2 RID: 2754
						public LambdaParameterValueProvider_IComponentData<COwnedByPlayer>.Runtime runtime_player;
					}
				}
			}
		}

		// Token: 0x0200040F RID: 1039
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerColourView.ViewData>
		{
			// Token: 0x06000BA6 RID: 2982 RVA: 0x00034AD2 File Offset: 0x00032CD2
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlayerColourView>(false);
			}

			// Token: 0x06000BA7 RID: 2983 RVA: 0x00034ADB File Offset: 0x00032CDB
			public bool IsChangedFrom(PlayerColourView.ViewData check)
			{
				return this.PlayerID != check.PlayerID;
			}

			// Token: 0x04000AC3 RID: 2755
			[Key(0)]
			public int PlayerID;
		}
	}
}
