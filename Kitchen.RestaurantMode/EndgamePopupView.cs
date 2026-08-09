using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Controllers;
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
	// Token: 0x0200013A RID: 314
	public class EndgamePopupView : BaseDismissableView<EndgamePopupView.ViewData, EndgamePopupView.ResponseData>
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x00012E80 File Offset: 0x00011080
		protected override void UpdateData(EndgamePopupView.ViewData view_data)
		{
			if (!this.IsUpdated)
			{
				this.WaitingForPlayers = new HashSet<int>();
				for (int i = 0; i < view_data.Inputs.Count; i++)
				{
					this.WaitingForPlayers.Add(i);
				}
				this.IsUpdated = true;
			}
			for (int j = 0; j < view_data.Inputs.Count; j++)
			{
				PlayerInputData playerInputData = view_data.Inputs[j];
				if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed && this.WaitingForPlayers.Contains(j))
				{
					this.WaitingForPlayers.Remove(j);
					string text = ColorUtility.ToHtmlStringRGB(Players.Main.Get(playerInputData.PlayerID).Profile.Colour);
					TextMeshPro continueTicks = this.ContinueTicks;
					continueTicks.text = continueTicks.text + "<color=#" + text + ">T</color>";
				}
			}
			this.IsComplete = this.WaitingForPlayers.Count == 0;
		}

		// Token: 0x040002D9 RID: 729
		[SerializeField]
		[Header("References")]
		private TextMeshPro ContinueTicks;

		// Token: 0x040002DA RID: 730
		[Header("State")]
		private bool IsUpdated;

		// Token: 0x040002DB RID: 731
		private HashSet<int> WaitingForPlayers;

		// Token: 0x0200013B RID: 315
		public class UpdateView : ResponsiveViewSystemBase<EndgamePopupView.ViewData, EndgamePopupView.ResponseData>
		{
			// Token: 0x0600041C RID: 1052 RVA: 0x00012F80 File Offset: 0x00011180
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600041F RID: 1055 RVA: 0x00013086 File Offset: 0x00011286
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = EndgamePopupView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x000130BC File Offset: 0x000112BC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CEndGamePopup>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040002DC RID: 732
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040002DD RID: 733
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200013D RID: 317
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000423 RID: 1059 RVA: 0x00013148 File Offset: 0x00011348
				public void OriginalLambdaBody(Entity entity, ref CEndGamePopup info, [In] ref CLinkedView linked_view, [In] ref DynamicBuffer<CCapturedUserInput> input_users)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, ref info, in linked_view, in input_users);
				}

				// Token: 0x06000424 RID: 1060 RVA: 0x00013168 File Offset: 0x00011368
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000425 RID: 1061 RVA: 0x000131AC File Offset: 0x000113AC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						ref CEndGamePopup ptr = ref runtimes.runtime_info.For(i);
						ref CLinkedView ptr2 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, ref ptr, ref ptr2, ref dynamicBuffer);
					}
				}

				// Token: 0x06000426 RID: 1062 RVA: 0x00013236 File Offset: 0x00011436
				public void ScheduleTimeInitialize(EndgamePopupView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000427 RID: 1063 RVA: 0x00013250 File Offset: 0x00011450
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040002DF RID: 735
				public EndgamePopupView.UpdateView hostInstance;

				// Token: 0x040002E0 RID: 736
				private EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040002E1 RID: 737
				[NativeDisableUnsafePtrRestriction]
				private unsafe EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040002E2 RID: 738
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200013E RID: 318
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000428 RID: 1064 RVA: 0x00013271 File Offset: 0x00011471
					public void ScheduleTimeInitialize(EndgamePopupView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000429 RID: 1065 RVA: 0x000132A8 File Offset: 0x000114A8
					public EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new EndgamePopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040002E3 RID: 739
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040002E4 RID: 740
					private LambdaParameterValueProvider_IComponentData<CEndGamePopup> forParameter_info;

					// Token: 0x040002E5 RID: 741
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040002E6 RID: 742
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x0200013F RID: 319
					public struct Runtimes
					{
						// Token: 0x040002E7 RID: 743
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040002E8 RID: 744
						public LambdaParameterValueProvider_IComponentData<CEndGamePopup>.Runtime runtime_info;

						// Token: 0x040002E9 RID: 745
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040002EA RID: 746
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x02000140 RID: 320
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<EndgamePopupView.ViewData>
		{
			// Token: 0x0600042A RID: 1066 RVA: 0x0000F560 File Offset: 0x0000D760
			public bool IsChangedFrom(EndgamePopupView.ViewData check)
			{
				return true;
			}

			// Token: 0x040002EB RID: 747
			[Key(0)]
			public List<PlayerInputData> Inputs;
		}

		// Token: 0x02000141 RID: 321
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600042B RID: 1067 RVA: 0x00013317 File Offset: 0x00011517
			// (set) Token: 0x0600042C RID: 1068 RVA: 0x0001331F File Offset: 0x0001151F
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}
	}
}
