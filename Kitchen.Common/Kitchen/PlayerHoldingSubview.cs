using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Kitchen
{
	// Token: 0x02000423 RID: 1059
	[Serializable]
	public class PlayerHoldingSubview : UpdatableObjectView<PlayerHoldingSubview.ViewData>
	{
		// Token: 0x06000BEC RID: 3052 RVA: 0x000360E0 File Offset: 0x000342E0
		public override void Initialise()
		{
			base.Initialise();
			foreach (Transform transform in this.StoragePositions)
			{
				this.StorageItems.Add(null);
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00036140 File Offset: 0x00034340
		private void Update()
		{
			if (this.Animator)
			{
				this.Animator.SetBool(PlayerHoldingSubview.IsHolding, this.UseHoldPose);
				this.Animator.SetBool(PlayerHoldingSubview.IsReadyToInteract, this.Data.IsReadyToInteract);
				this.Animator.SetBool(PlayerHoldingSubview.IsInteracting, this.Data.IsInteracting);
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000361A8 File Offset: 0x000343A8
		protected override void UpdateData(PlayerHoldingSubview.ViewData view_data)
		{
			PlayerHoldingSubview.ViewData data = this.Data;
			this.Data = view_data;
			if (data.UsingToolID != this.Data.UsingToolID || data.HeldItemID != this.Data.HeldItemID || data.IsHolding != this.Data.IsHolding)
			{
				this.SetHoldPose(this.Data.UsingToolID, this.Data.IsHolding);
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00036218 File Offset: 0x00034418
		private void CreateTool(int tool_id)
		{
			if (!this.ToolContainer)
			{
				return;
			}
			Item item;
			if (tool_id == 0 || !GameData.Main.TryGet<Item>(tool_id, out item, false))
			{
				this.ToolContainer.SetActive(false);
				return;
			}
			GameObject toolContainer = this.ToolContainer;
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(item.Prefab, toolContainer.transform.parent, true);
			gameObject.transform.position = toolContainer.transform.position;
			gameObject.transform.rotation = toolContainer.transform.rotation;
			gameObject.transform.localScale = toolContainer.transform.localScale;
			gameObject.SetActive(true);
			this.ToolContainer = gameObject;
			global::UnityEngine.Object.Destroy(toolContainer);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000362C8 File Offset: 0x000344C8
		private void SetHoldPose(int tool_id, bool is_holding)
		{
			this.UseHoldPose = is_holding;
			Item item;
			if (tool_id != 0 && GameData.Main.TryGet<Item>(tool_id, out item, true) && item.HoldPose != ToolAttachPoint.NoPose)
			{
				this.UseHoldPose |= !item.HoldPose.HasFreeHand();
				this.SetHoldPose(item.HoldPose);
				return;
			}
			this.SetHoldPose(ToolAttachPoint.Generic);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00036328 File Offset: 0x00034528
		public override void SetHeldItem(IObjectView held_item, int storage_index, bool is_tool)
		{
			if (storage_index >= 0)
			{
				this.PlaceItemIntoStorage(held_item, storage_index);
				return;
			}
			if (is_tool)
			{
				if (!this.ToolContainer)
				{
					return;
				}
				if (held_item != this.CurrentTool)
				{
					if ((MonoBehaviour)this.CurrentTool != null && this.CurrentTool.GameObject.transform.parent == this.ToolContainer.transform)
					{
						this.CurrentTool.ParentDestroyed();
					}
					if (held_item != null)
					{
						held_item.SetParent(this.ToolContainer.transform, true);
					}
					this.CurrentTool = held_item;
					return;
				}
			}
			else
			{
				base.SetHeldItem(held_item, storage_index, is_tool);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000363C8 File Offset: 0x000345C8
		public bool PlaceItemIntoStorage(IObjectView obj, int index)
		{
			if (index < 0 || index >= this.StorageItems.Count)
			{
				return false;
			}
			IObjectView objectView = this.StorageItems[index];
			if (obj != objectView)
			{
				if ((MonoBehaviour)objectView != null && objectView.GameObject.transform.parent == this.StoragePositions[index])
				{
					objectView.ParentDestroyed();
				}
				if (obj != null)
				{
					obj.SetParent(this.StoragePositions[index], true);
				}
				this.StorageItems[index] = obj;
			}
			return true;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00036458 File Offset: 0x00034658
		private void SetHoldPose(ToolAttachPoint hold_pose)
		{
			this.HoldPose = hold_pose;
			if (this.PrimaryHandConstraint)
			{
				this.PrimaryHandConstraint.weight = (float)(this.HoldPose.HasFreeHand() ? 0 : 1);
			}
			foreach (PosedConstraint posedConstraint in this.Constraints)
			{
				posedConstraint.SetPose(hold_pose);
			}
		}

		// Token: 0x04000B05 RID: 2821
		[SerializeField]
		[Header("References")]
		private List<PosedConstraint> Constraints;

		// Token: 0x04000B06 RID: 2822
		[SerializeField]
		private TwoBoneIKConstraint PrimaryHandConstraint;

		// Token: 0x04000B07 RID: 2823
		[SerializeField]
		private List<Transform> StoragePositions = new List<Transform>();

		// Token: 0x04000B08 RID: 2824
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000B09 RID: 2825
		[SerializeField]
		private GameObject ToolContainer;

		// Token: 0x04000B0A RID: 2826
		[Header("State")]
		private List<IObjectView> StorageItems = new List<IObjectView>();

		// Token: 0x04000B0B RID: 2827
		private ToolAttachPoint HoldPose;

		// Token: 0x04000B0C RID: 2828
		private PlayerHoldingSubview.ViewData Data;

		// Token: 0x04000B0D RID: 2829
		private bool UseHoldPose;

		// Token: 0x04000B0E RID: 2830
		private IObjectView CurrentTool;

		// Token: 0x04000B0F RID: 2831
		private static readonly int IsHolding = Animator.StringToHash("IsHolding");

		// Token: 0x04000B10 RID: 2832
		private static readonly int IsReadyToInteract = Animator.StringToHash("IsReadyToInteract");

		// Token: 0x04000B11 RID: 2833
		private static readonly int IsInteracting = Animator.StringToHash("IsInteracting");

		// Token: 0x02000424 RID: 1060
		public class UpdateView : IncrementalViewSystemBase<PlayerHoldingSubview.ViewData>
		{
			// Token: 0x06000BF6 RID: 3062 RVA: 0x0003652C File Offset: 0x0003472C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000BF9 RID: 3065 RVA: 0x00036682 File Offset: 0x00034882
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlayerHoldingSubview.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000BFA RID: 3066 RVA: 0x000366B8 File Offset: 0x000348B8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CPlayer>(),
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CItemHolder>(),
					ComponentType.ReadOnly<CToolUser>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000B12 RID: 2834
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000B13 RID: 2835
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000425 RID: 1061
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000BFB RID: 3067 RVA: 0x0003674B File Offset: 0x0003494B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CItemHolder holding, [In] ref CToolUser tool_user)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in holding, in tool_user);
				}

				// Token: 0x06000BFC RID: 3068 RVA: 0x0003676C File Offset: 0x0003496C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000BFD RID: 3069 RVA: 0x000367B0 File Offset: 0x000349B0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_holding.For(i), runtimes.runtime_tool_user.For(i));
					}
				}

				// Token: 0x06000BFE RID: 3070 RVA: 0x00036841 File Offset: 0x00034A41
				public void ScheduleTimeInitialize(PlayerHoldingSubview.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000BFF RID: 3071 RVA: 0x0003685C File Offset: 0x00034A5C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000B14 RID: 2836
				public PlayerHoldingSubview.UpdateView hostInstance;

				// Token: 0x04000B15 RID: 2837
				private PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000B16 RID: 2838
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000B17 RID: 2839
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000426 RID: 1062
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000C00 RID: 3072 RVA: 0x00036880 File Offset: 0x00034A80
					public void ScheduleTimeInitialize(PlayerHoldingSubview.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_holding.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_tool_user.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000C01 RID: 3073 RVA: 0x000368D0 File Offset: 0x00034AD0
					public PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlayerHoldingSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_holding = this.forParameter_holding.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_tool_user = this.forParameter_tool_user.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000B18 RID: 2840
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000B19 RID: 2841
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000B1A RID: 2842
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000B1B RID: 2843
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holding;

					// Token: 0x04000B1C RID: 2844
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CToolUser> forParameter_tool_user;

					// Token: 0x02000427 RID: 1063
					public struct Runtimes
					{
						// Token: 0x04000B1D RID: 2845
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000B1E RID: 2846
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000B1F RID: 2847
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000B20 RID: 2848
						public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holding;

						// Token: 0x04000B21 RID: 2849
						public LambdaParameterValueProvider_IComponentData<CToolUser>.Runtime runtime_tool_user;
					}
				}
			}
		}

		// Token: 0x02000428 RID: 1064
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerHoldingSubview.ViewData>
		{
			// Token: 0x06000C02 RID: 3074 RVA: 0x00036958 File Offset: 0x00034B58
			public bool IsChangedFrom(PlayerHoldingSubview.ViewData check)
			{
				return this.IsReadyToInteract != check.IsReadyToInteract || this.HeldItemID != check.HeldItemID || this.IsInteracting != check.IsInteracting || this.UsingToolID != check.UsingToolID || this.IsHolding != check.IsHolding;
			}

			// Token: 0x06000C03 RID: 3075 RVA: 0x000369B0 File Offset: 0x00034BB0
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlayerHoldingSubview>(false);
			}

			// Token: 0x04000B22 RID: 2850
			[Key(0)]
			public bool IsReadyToInteract;

			// Token: 0x04000B23 RID: 2851
			[Key(1)]
			public bool IsInteracting;

			// Token: 0x04000B24 RID: 2852
			[Key(2)]
			public int HeldItemID;

			// Token: 0x04000B25 RID: 2853
			[Key(3)]
			public int UsingToolID;

			// Token: 0x04000B26 RID: 2854
			[Key(4)]
			public bool IsHolding;
		}
	}
}
