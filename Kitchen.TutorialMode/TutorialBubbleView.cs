using System;
using System.Runtime.InteropServices;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class TutorialBubbleView : UpdatableObjectView<TutorialBubbleView.ViewData>
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00005C50 File Offset: 0x00003E50
		protected override void UpdateData(TutorialBubbleView.ViewData data)
		{
			if (data.ButtonPrompt != Button.None)
			{
				this.PromptElement.SetButtonForAll(Controls.Get(data.ButtonPrompt));
				this.PromptElement.gameObject.SetActive(true);
				this.PromptElement.Animate(data.Animation);
			}
			else
			{
				this.PromptElement.gameObject.SetActive(false);
			}
			this.Description.text = this.TutorialLocalisation[data.Message].Description;
			if (this.Animator != null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x04000089 RID: 137
		[SerializeField]
		[Header("References")]
		private TextMeshPro Description;

		// Token: 0x0400008A RID: 138
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400008B RID: 139
		[SerializeField]
		private InputPromptElement PromptElement;

		// Token: 0x0400008C RID: 140
		[SerializeField]
		[FormerlySerializedAs("Localisation")]
		private TutorialLocalisation TutorialLocalisation;

		// Token: 0x0200003B RID: 59
		public class UpdateView : IncrementalViewSystemBase<TutorialBubbleView.ViewData>
		{
			// Token: 0x060000AC RID: 172 RVA: 0x00005CF8 File Offset: 0x00003EF8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00005DCA File Offset: 0x00003FCA
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = TutorialBubbleView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00005E00 File Offset: 0x00004000
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CTutorialBubble>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400008D RID: 141
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400008E RID: 142
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200003C RID: 60
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060000B1 RID: 177 RVA: 0x00005E73 File Offset: 0x00004073
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CTutorialBubble info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x060000B2 RID: 178 RVA: 0x00005E90 File Offset: 0x00004090
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060000B3 RID: 179 RVA: 0x00005ED4 File Offset: 0x000040D4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x060000B4 RID: 180 RVA: 0x00005F56 File Offset: 0x00004156
				public void ScheduleTimeInitialize(TutorialBubbleView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060000B5 RID: 181 RVA: 0x00005F70 File Offset: 0x00004170
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400008F RID: 143
				public TutorialBubbleView.UpdateView hostInstance;

				// Token: 0x04000090 RID: 144
				private TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000091 RID: 145
				[NativeDisableUnsafePtrRestriction]
				private unsafe TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000092 RID: 146
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200003D RID: 61
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060000B6 RID: 182 RVA: 0x00005F91 File Offset: 0x00004191
					public void ScheduleTimeInitialize(TutorialBubbleView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060000B7 RID: 183 RVA: 0x00005FC8 File Offset: 0x000041C8
					public TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000093 RID: 147
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000094 RID: 148
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000095 RID: 149
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000096 RID: 150
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CTutorialBubble> forParameter_info;

					// Token: 0x0200003E RID: 62
					public struct Runtimes
					{
						// Token: 0x04000097 RID: 151
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000098 RID: 152
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000099 RID: 153
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x0400009A RID: 154
						public LambdaParameterValueProvider_IComponentData<CTutorialBubble>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x0200003F RID: 63
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<TutorialBubbleView.ViewData>
		{
			// Token: 0x060000B8 RID: 184 RVA: 0x00006039 File Offset: 0x00004239
			public bool IsChangedFrom(TutorialBubbleView.ViewData check)
			{
				return this.Message != check.Message || this.ButtonPrompt != check.ButtonPrompt || this.Animation != check.Animation;
			}

			// Token: 0x0400009B RID: 155
			[Key(0)]
			public TutorialMessage Message;

			// Token: 0x0400009C RID: 156
			[Key(1)]
			public Button ButtonPrompt;

			// Token: 0x0400009D RID: 157
			[Key(2)]
			public InputPromptAnimation Animation;
		}
	}
}
