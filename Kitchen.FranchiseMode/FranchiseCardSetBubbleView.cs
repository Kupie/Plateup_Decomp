using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public class FranchiseCardSetBubbleView : UpdatableObjectView<FranchiseCardSetBubbleView.ViewData>
	{
		// Token: 0x060003DE RID: 990 RVA: 0x00016BF4 File Offset: 0x00014DF4
		protected override void UpdateData(FranchiseCardSetBubbleView.ViewData data)
		{
			for (int i = 0; i < data.Cards.Count; i++)
			{
				int num = data.Cards[i];
				Unlock unlock;
				if (GameData.Main.TryGet<Unlock>(num, out unlock, false))
				{
					this.AddText(i, unlock.Name, unlock.Colour);
				}
			}
			if (this.Animator == null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00016C68 File Offset: 0x00014E68
		private void AddText(int index, string content, Color colour)
		{
			TextMeshPro textMeshPro = global::UnityEngine.Object.Instantiate<TextMeshPro>(this.UpgradesText, this.UpgradesText.transform.parent);
			textMeshPro.transform.localPosition = this.UpgradesText.transform.localPosition + (float)(index % 5) * this.VerticalOffset + (float)(index / 5) * this.HorizontalOffset;
			textMeshPro.gameObject.SetActive(true);
			textMeshPro.text = content;
			textMeshPro.color = colour;
		}

		// Token: 0x040003A9 RID: 937
		[Header("Configuration")]
		[SerializeField]
		private Vector3 VerticalOffset = new Vector3(0f, -0.2f, 0f);

		// Token: 0x040003AA RID: 938
		[SerializeField]
		private Vector3 HorizontalOffset = new Vector3(1.4f, 0f, 0f);

		// Token: 0x040003AB RID: 939
		[SerializeField]
		[Header("References")]
		private TextMeshPro Title;

		// Token: 0x040003AC RID: 940
		[SerializeField]
		private TextMeshPro Description;

		// Token: 0x040003AD RID: 941
		[SerializeField]
		private TextMeshPro UpgradesText;

		// Token: 0x040003AE RID: 942
		[SerializeField]
		private Animator Animator;

		// Token: 0x02000158 RID: 344
		public class UpdateView : IncrementalViewSystemBase<FranchiseCardSetBubbleView.ViewData>
		{
			// Token: 0x060003E1 RID: 993 RVA: 0x00016D28 File Offset: 0x00014F28
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060003E4 RID: 996 RVA: 0x00016DF3 File Offset: 0x00014FF3
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = FranchiseCardSetBubbleView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x00016E28 File Offset: 0x00015028
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCardSetBubble>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040003AF RID: 943
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040003B0 RID: 944
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000159 RID: 345
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003E6 RID: 998 RVA: 0x00016E9B File Offset: 0x0001509B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CCardSetBubble bubble)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in bubble);
				}

				// Token: 0x060003E7 RID: 999 RVA: 0x00016EB8 File Offset: 0x000150B8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003E8 RID: 1000 RVA: 0x00016EFC File Offset: 0x000150FC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_bubble.For(i));
					}
				}

				// Token: 0x060003E9 RID: 1001 RVA: 0x00016F7E File Offset: 0x0001517E
				public void ScheduleTimeInitialize(FranchiseCardSetBubbleView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060003EA RID: 1002 RVA: 0x00016F98 File Offset: 0x00015198
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040003B1 RID: 945
				public FranchiseCardSetBubbleView.UpdateView hostInstance;

				// Token: 0x040003B2 RID: 946
				private FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040003B3 RID: 947
				[NativeDisableUnsafePtrRestriction]
				private unsafe FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040003B4 RID: 948
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200015A RID: 346
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003EB RID: 1003 RVA: 0x00016FB9 File Offset: 0x000151B9
					public void ScheduleTimeInitialize(FranchiseCardSetBubbleView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_bubble.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003EC RID: 1004 RVA: 0x00016FF0 File Offset: 0x000151F0
					public FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new FranchiseCardSetBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_bubble = this.forParameter_bubble.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003B5 RID: 949
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040003B6 RID: 950
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040003B7 RID: 951
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040003B8 RID: 952
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCardSetBubble> forParameter_bubble;

					// Token: 0x0200015B RID: 347
					public struct Runtimes
					{
						// Token: 0x040003B9 RID: 953
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040003BA RID: 954
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040003BB RID: 955
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040003BC RID: 956
						public LambdaParameterValueProvider_IComponentData<CCardSetBubble>.Runtime runtime_bubble;
					}
				}
			}
		}

		// Token: 0x0200015C RID: 348
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<FranchiseCardSetBubbleView.ViewData>
		{
			// Token: 0x060003ED RID: 1005 RVA: 0x00017061 File Offset: 0x00015261
			public bool IsChangedFrom(FranchiseCardSetBubbleView.ViewData check)
			{
				return !check.Cards.IsEquivalent(this.Cards);
			}

			// Token: 0x040003BD RID: 957
			[Key(0)]
			public DataObjectList Cards;
		}
	}
}
