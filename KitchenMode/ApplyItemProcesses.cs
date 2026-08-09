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
	// Token: 0x0200060F RID: 1551
	public class ApplyItemProcesses : GameSystemBase
	{
		// Token: 0x060011A8 RID: 4520 RVA: 0x0004CAAC File Offset: 0x0004ACAC
		private void Run(EntityCommandBuffer ecb, float dt, Entity e, CItem item)
		{
			if (item.IsPartial)
			{
				return;
			}
			Entity entity = default(Entity);
			CHeldBy cheldBy;
			CStoredBy cstoredBy;
			if (base.EntityManager.RequireComponent(e, out cheldBy) && cheldBy.Holder != default(Entity))
			{
				entity = cheldBy;
			}
			else if (base.EntityManager.RequireComponent(e, out cstoredBy))
			{
				entity = cstoredBy;
			}
			CAppliance cappliance;
			if (!base.EntityManager.RequireComponent(entity, out cappliance))
			{
				return;
			}
			if (base.HasComponent<CIsInactive>(entity) || base.HasComponent<CPreventUse>(entity))
			{
				return;
			}
			ApplianceProcessPair applianceProcessPair;
			bool flag = GameData.Main.ProcessesView.GetRelevantProcess(item, cappliance, out applianceProcessPair);
			if (!base.HasStatus(RestaurantStatus.HeatAllowOverchop) && applianceProcessPair.IsBad && applianceProcessPair.Process == GameData.Main.ReferableObjects.ChopProcess.ID)
			{
				flag = false;
				applianceProcessPair = default(ApplianceProcessPair);
			}
			CItemUndergoingProcess citemUndergoingProcess = default(CItemUndergoingProcess);
			if (base.HasComponent<CItemUndergoingProcess>(e))
			{
				citemUndergoingProcess = base.GetComponent<CItemUndergoingProcess>(e);
			}
			Entity entity2 = default(Entity);
			DynamicBuffer<CBeingActedOnBy> dynamicBuffer;
			if (!base.RequireBuffer<CBeingActedOnBy>(entity, out dynamicBuffer))
			{
				return;
			}
			float num = 0f;
			bool flag2 = false;
			foreach (CBeingActedOnBy cbeingActedOnBy in dynamicBuffer)
			{
				if (!base.HasComponent<CIsInteractor>(cbeingActedOnBy.Interactor) || base.GetComponent<CIsInteractor>(cbeingActedOnBy.Interactor).Mode == InteractionMode.Items)
				{
					CAutomatedInteractor cautomatedInteractor;
					CToolUser ctoolUser;
					if (base.Require<CAutomatedInteractor>(cbeingActedOnBy.Interactor, out cautomatedInteractor))
					{
						CAutomatedInteractorProcessRestriction cautomatedInteractorProcessRestriction;
						if (cautomatedInteractor.TransferOnly)
						{
							if (!citemUndergoingProcess.IsBeingSplit && citemUndergoingProcess.Process != 0)
							{
								continue;
							}
							flag2 = true;
						}
						else if (base.Require<CAutomatedInteractorProcessRestriction>(cbeingActedOnBy.Interactor, out cautomatedInteractorProcessRestriction))
						{
							if (citemUndergoingProcess.Process != 0)
							{
								if (cautomatedInteractorProcessRestriction.Process != citemUndergoingProcess.Process)
								{
									continue;
								}
								num += 1f;
							}
							else
							{
								if (cautomatedInteractorProcessRestriction.Process != applianceProcessPair.Process)
								{
									continue;
								}
								num += 1f;
							}
						}
						else
						{
							num += 1f;
						}
					}
					else if (citemUndergoingProcess.Process != 0 && base.Require<CToolUser>(cbeingActedOnBy.Interactor, out ctoolUser))
					{
						CProcessTool cprocessTool;
						if (base.Require<CProcessTool>(ctoolUser.CurrentTool, out cprocessTool) && cprocessTool.Process == citemUndergoingProcess.Process)
						{
							num += cprocessTool.Factor;
						}
						else
						{
							num += 1f;
						}
					}
					else
					{
						num += 1f;
					}
					if (entity2 == default(Entity) || citemUndergoingProcess.Actor == cbeingActedOnBy.Interactor)
					{
						entity2 = cbeingActedOnBy.Interactor;
					}
				}
			}
			float num2 = 1f;
			bool flag3 = false;
			Entity entity3 = entity;
			bool flag4 = flag2 && num == 0f;
			if (flag && (!base.HasComponent<CNoBadProcesses>(entity) || !applianceProcessPair.IsBad) && ((entity2 != default(Entity) && !flag4) || applianceProcessPair.IsAutomatic))
			{
				flag3 = true;
				if (!base.HasComponent<CAffectedBy.Marker>(entity))
				{
					goto IL_0438;
				}
				using (NativeArray<CAffectedBy>.Enumerator enumerator2 = base.GetBuffer<CAffectedBy>(entity).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						CAffectedBy caffectedBy = enumerator2.Current;
						if (base.HasComponent<CAppliesEffect>(caffectedBy) && base.GetComponent<CAppliesEffect>(caffectedBy).IsActive && base.HasComponent<CApplianceSpeedModifier>(caffectedBy))
						{
							CApplianceSpeedModifier component = base.GetComponent<CApplianceSpeedModifier>(caffectedBy);
							if (component.AffectsAllProcesses || component.Process == applianceProcessPair.Process)
							{
								num2 *= 1f + (applianceProcessPair.IsBad ? component.BadSpeed : component.Speed);
							}
						}
					}
					goto IL_0438;
				}
			}
			CSplittableItem csplittableItem;
			if (base.EntityManager.RequireComponent(e, out csplittableItem) && csplittableItem.RemainingCount > 0 && !csplittableItem.AllowMergeSplit)
			{
				if (entity2 != default(Entity))
				{
					flag3 = true;
					entity3 = default(Entity);
					applianceProcessPair = new ApplianceProcessPair(-1, false, csplittableItem.SplitSpeed, false);
					if (flag4)
					{
						num = 1f;
					}
				}
				else
				{
					flag3 = false;
					if (base.HasComponent<CItemUndergoingProcess>(e))
					{
						ecb.RemoveComponent<CItemUndergoingProcess>(e);
					}
				}
			}
			IL_0438:
			if (!flag3)
			{
				if (base.HasStatus(RestaurantStatus.HeatNoChopLinger) && citemUndergoingProcess.Process == GameData.Main.ReferableObjects.ChopProcess.ID && !citemUndergoingProcess.IsAutomatic)
				{
					ecb.RemoveComponent<CItemUndergoingProcess>(e);
				}
				return;
			}
			if (!base.HasComponent<CItemUndergoingProcess>(e))
			{
				ecb.AddComponent<CItemUndergoingProcess>(e);
			}
			bool flag5 = base.Has<SCheatInstantProcesses>();
			bool flag6 = base.Has<SCheatNoBadProcesses>();
			bool flag7 = base.Has<SCheatNoProcesses>();
			float num3 = applianceProcessPair.Speed * num2 * (applianceProcessPair.IsAutomatic ? 1f : num) * (float)(flag5 ? 10 : 1);
			if (flag6 && applianceProcessPair.IsBad)
			{
				num3 = 0f;
			}
			if (flag7)
			{
				num3 = 0f;
			}
			float num4 = dt * num3;
			if (citemUndergoingProcess.Process == applianceProcessPair.Process)
			{
				citemUndergoingProcess.IsBad = applianceProcessPair.IsBad;
				citemUndergoingProcess.Progress = Mathf.Clamp01(citemUndergoingProcess.Progress + num4);
				citemUndergoingProcess.Actor = (applianceProcessPair.IsAutomatic ? default(Entity) : entity2);
				citemUndergoingProcess.Appliance = entity3;
				citemUndergoingProcess.IsAutomatic = applianceProcessPair.IsAutomatic;
				citemUndergoingProcess.CurrentChange = num3;
				ecb.SetComponent<CItemUndergoingProcess>(e, citemUndergoingProcess);
				return;
			}
			ecb.SetComponent<CItemUndergoingProcess>(e, new CItemUndergoingProcess
			{
				Process = applianceProcessPair.Process,
				Progress = num4,
				IsBad = applianceProcessPair.IsBad,
				Actor = entity2,
				Appliance = entity3,
				IsAutomatic = applianceProcessPair.IsAutomatic,
				CurrentChange = num3
			});
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0004D0B8 File Offset: 0x0004B2B8
		protected override void OnUpdate()
		{
			ApplyItemProcesses.<>c__DisplayClass1_0 CS$<>8__locals1 = default(ApplyItemProcesses.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0004D224 File Offset: 0x0004B424
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyItemProcesses.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = ApplyItemProcesses.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0004D294 File Offset: 0x0004B494
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemUndergoingProcess>(),
				ComponentType.ReadOnly<CItem>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0004D308 File Offset: 0x0004B508
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001181 RID: 4481
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001182 RID: 4482
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04001183 RID: 4483
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04001184 RID: 4484
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000612 RID: 1554
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060011B3 RID: 4531 RVA: 0x0004D377 File Offset: 0x0004B577
			internal void OriginalLambdaBody(Entity e, ref CItemUndergoingProcess process, in CItem item)
			{
				process.CurrentChange = 0f;
			}

			// Token: 0x060011B4 RID: 4532 RVA: 0x0004D384 File Offset: 0x0004B584
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011B5 RID: 4533 RVA: 0x0004D3C8 File Offset: 0x0004B5C8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_process.For(i), runtimes.runtime_item.For(i));
				}
			}

			// Token: 0x060011B6 RID: 4534 RVA: 0x0004D43B File Offset: 0x0004B63B
			public void ScheduleTimeInitialize(ApplyItemProcesses componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060011B7 RID: 4535 RVA: 0x0004D44C File Offset: 0x0004B64C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400118A RID: 4490
			private ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400118B RID: 4491
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400118C RID: 4492
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000613 RID: 1555
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011B8 RID: 4536 RVA: 0x0004D46D File Offset: 0x0004B66D
				public void ScheduleTimeInitialize(ApplyItemProcesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060011B9 RID: 4537 RVA: 0x0004D498 File Offset: 0x0004B698
				public ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400118D RID: 4493
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400118E RID: 4494
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_process;

				// Token: 0x0400118F RID: 4495
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

				// Token: 0x02000614 RID: 1556
				public struct Runtimes
				{
					// Token: 0x04001190 RID: 4496
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001191 RID: 4497
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.Runtime runtime_process;

					// Token: 0x04001192 RID: 4498
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;
				}
			}
		}

		// Token: 0x02000615 RID: 1557
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060011BA RID: 4538 RVA: 0x0004D4F2 File Offset: 0x0004B6F2
			internal void OriginalLambdaBody(Entity e, in CItem item)
			{
				this.<>4__this.Run(this.ecb, this.dt, e, item);
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x0004D512 File Offset: 0x0004B712
			public void ReadFromDisplayClass(ref ApplyItemProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
				this.dt = displayClass.dt;
			}

			// Token: 0x060011BC RID: 4540 RVA: 0x0004D538 File Offset: 0x0004B738
			public void WriteToDisplayClass(ref ApplyItemProcesses.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
				displayClass.dt = this.dt;
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x0004D560 File Offset: 0x0004B760
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011BE RID: 4542 RVA: 0x0004D5A4 File Offset: 0x0004B7A4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_item.For(i));
				}
			}

			// Token: 0x060011BF RID: 4543 RVA: 0x0004D608 File Offset: 0x0004B808
			public void ScheduleTimeInitialize(ApplyItemProcesses componentSystem, ref ApplyItemProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060011C0 RID: 4544 RVA: 0x0004D620 File Offset: 0x0004B820
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001193 RID: 4499
			public ApplyItemProcesses <>4__this;

			// Token: 0x04001194 RID: 4500
			public EntityCommandBuffer ecb;

			// Token: 0x04001195 RID: 4501
			public float dt;

			// Token: 0x04001196 RID: 4502
			private ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001197 RID: 4503
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001198 RID: 4504
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000616 RID: 1558
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011C1 RID: 4545 RVA: 0x0004D641 File Offset: 0x0004B841
				public void ScheduleTimeInitialize(ApplyItemProcesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060011C2 RID: 4546 RVA: 0x0004D660 File Offset: 0x0004B860
				public ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyItemProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001199 RID: 4505
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400119A RID: 4506
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

				// Token: 0x02000617 RID: 1559
				public struct Runtimes
				{
					// Token: 0x0400119B RID: 4507
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400119C RID: 4508
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;
				}
			}
		}
	}
}
