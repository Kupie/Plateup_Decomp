using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017D RID: 381
	public class EndPracticeView : BaseDismissableView<EndPracticeView.ViewData, EndPracticeView.ResponseData>
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x00016624 File Offset: 0x00014824
		protected override void UpdateData(EndPracticeView.ViewData view_data)
		{
			if (!view_data.Paused)
			{
				this.Consent.SetPlayers(view_data.Inputs);
				for (int i = 0; i < view_data.Inputs.Count; i++)
				{
					PlayerInputData playerInputData = view_data.Inputs[i];
					if (playerInputData.Input.State.SecondaryAction1 == ButtonState.Pressed)
					{
						this.Consent.SetConsent(playerInputData.PlayerID, !this.Consent.GetConsent(playerInputData.PlayerID));
					}
					else if (playerInputData.Input.State.IsUnconsenting || playerInputData.Input.IsCaptured)
					{
						this.Consent.SetConsent(playerInputData.PlayerID, false);
					}
				}
			}
			this.PromptElement.SetButtonForAll(Controls.Interact3);
			this.HasPlayers = view_data.Inputs.Count > 0;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00016703 File Offset: 0x00014903
		private void Update()
		{
			this.IsComplete = this.HasPlayers && this.Consent.IsCompleted;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00016724 File Offset: 0x00014924
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsComplete != this.ReportedState)
			{
				this.ReportedState = this.IsComplete;
				state = new EndPracticeView.ResponseData
				{
					IsComplete = this.IsComplete
				};
				return true;
			}
			return false;
		}

		// Token: 0x04000392 RID: 914
		[SerializeField]
		[Header("References")]
		private InputPromptElement PromptElement;

		// Token: 0x04000393 RID: 915
		[SerializeField]
		private ConsentElement Consent;

		// Token: 0x04000394 RID: 916
		[Header("State")]
		private bool HasPlayers;

		// Token: 0x04000395 RID: 917
		private HashSet<int> Consents = new HashSet<int>();

		// Token: 0x04000396 RID: 918
		private bool ReportedState;

		// Token: 0x0200017E RID: 382
		public class UpdateView : ResponsiveViewSystemBase<EndPracticeView.ViewData, EndPracticeView.ResponseData>
		{
			// Token: 0x060004ED RID: 1261 RVA: 0x00016784 File Offset: 0x00014984
			protected override void OnUpdate()
			{
				EndPracticeView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(EndPracticeView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.is_paused = base.Time.IsPaused;
				ForEachLambdaJobDescription entities = base.Entities;
				EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060004EF RID: 1263 RVA: 0x00016848 File Offset: 0x00014A48
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = EndPracticeView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060004F0 RID: 1264 RVA: 0x00016880 File Offset: 0x00014A80
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<LeavePracticeMode.SLeavePracticeView>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000397 RID: 919
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000398 RID: 920
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000181 RID: 385
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060004F5 RID: 1269 RVA: 0x00016920 File Offset: 0x00014B20
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref LeavePracticeMode.SLeavePracticeView ready, in CLinkedView linked_view, in DynamicBuffer<CCapturedUserInput> input_users)
				{
					EndPracticeView.UpdateView.<>c__DisplayClass0_1 CS$<>8__locals1 = new EndPracticeView.UpdateView.<>c__DisplayClass0_1();
					List<PlayerInputData> list = this.<>4__this.EntityManager.GatherInputs(input_users);
					this.<>4__this.SendUpdate(linked_view, new EndPracticeView.ViewData
					{
						Inputs = list,
						Paused = this.is_paused
					}, MessageType.ViewUpdate, 0);
					CS$<>8__locals1.result = default(EndPracticeView.ResponseData);
					if (this.<>4__this.ApplyUpdates(linked_view.Identifier, delegate(EndPracticeView.ResponseData data)
					{
						CS$<>8__locals1.result = data;
					}, true))
					{
						ready.Ready = CS$<>8__locals1.result.IsComplete;
					}
				}

				// Token: 0x060004F6 RID: 1270 RVA: 0x000169C0 File Offset: 0x00014BC0
				public void ReadFromDisplayClass(ref EndPracticeView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_paused = displayClass.is_paused;
				}

				// Token: 0x060004F7 RID: 1271 RVA: 0x000169DA File Offset: 0x00014BDA
				public void WriteToDisplayClass(ref EndPracticeView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_paused = this.is_paused;
				}

				// Token: 0x060004F8 RID: 1272 RVA: 0x000169F4 File Offset: 0x00014BF4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060004F9 RID: 1273 RVA: 0x00016A38 File Offset: 0x00014C38
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref LeavePracticeMode.SLeavePracticeView ptr = ref runtimes.runtime_ready.For(i);
						ref CLinkedView ptr2 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, in ptr2, in dynamicBuffer);
					}
				}

				// Token: 0x060004FA RID: 1274 RVA: 0x00016AD1 File Offset: 0x00014CD1
				public void ScheduleTimeInitialize(EndPracticeView.UpdateView componentSystem, ref EndPracticeView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060004FB RID: 1275 RVA: 0x00016AEC File Offset: 0x00014CEC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400039C RID: 924
				public EndPracticeView.UpdateView <>4__this;

				// Token: 0x0400039D RID: 925
				public bool is_paused;

				// Token: 0x0400039E RID: 926
				private EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400039F RID: 927
				[NativeDisableUnsafePtrRestriction]
				private unsafe EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040003A0 RID: 928
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000182 RID: 386
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060004FC RID: 1276 RVA: 0x00016B10 File Offset: 0x00014D10
					public void ScheduleTimeInitialize(EndPracticeView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ready.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060004FD RID: 1277 RVA: 0x00016B60 File Offset: 0x00014D60
					public EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new EndPracticeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_ready = this.forParameter_ready.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003A1 RID: 929
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040003A2 RID: 930
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040003A3 RID: 931
					private LambdaParameterValueProvider_IComponentData<LeavePracticeMode.SLeavePracticeView> forParameter_ready;

					// Token: 0x040003A4 RID: 932
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040003A5 RID: 933
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x02000183 RID: 387
					public struct Runtimes
					{
						// Token: 0x040003A6 RID: 934
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040003A7 RID: 935
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040003A8 RID: 936
						public LambdaParameterValueProvider_IComponentData<LeavePracticeMode.SLeavePracticeView>.Runtime runtime_ready;

						// Token: 0x040003A9 RID: 937
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040003AA RID: 938
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x02000184 RID: 388
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<EndPracticeView.ViewData>
		{
			// Token: 0x060004FE RID: 1278 RVA: 0x0000F560 File Offset: 0x0000D760
			public bool IsChangedFrom(EndPracticeView.ViewData check)
			{
				return true;
			}

			// Token: 0x040003AB RID: 939
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x040003AC RID: 940
			[Key(1)]
			public bool Paused;
		}

		// Token: 0x02000185 RID: 389
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x1700000F RID: 15
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x00016BE6 File Offset: 0x00014DE6
			// (set) Token: 0x06000500 RID: 1280 RVA: 0x00016BEE File Offset: 0x00014DEE
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}
	}
}
