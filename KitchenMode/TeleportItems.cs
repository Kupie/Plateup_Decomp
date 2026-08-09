using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000D9 RID: 217
	[UpdateBefore(typeof(PushItems))]
	[UpdateAfter(typeof(ApplyItemProcesses))]
	public class TeleportItems : GameSystemBase
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000A198 File Offset: 0x00008398
		protected override void OnUpdate()
		{
			TeleportItems.<>c__DisplayClass0_0 CS$<>8__locals1 = default(TeleportItems.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000A254 File Offset: 0x00008454
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TeleportItems.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000A28C File Offset: 0x0000848C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadWrite<CConveyTeleport>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDisableAutomation>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040001BD RID: 445
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001BE RID: 446
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000DB RID: 219
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600018A RID: 394 RVA: 0x0000A338 File Offset: 0x00008538
			internal void OriginalLambdaBody(Entity e, ref CItemHolder holder, ref CConveyTeleport teleport)
			{
				teleport.CurrentCooldown -= this.dt;
				if (this.<>4__this.Has<CHeldBy>(e))
				{
					teleport.HasReceivedTeleport = false;
					teleport.CurrentCooldown = 0f;
					return;
				}
				bool flag = this.<>4__this.Has<CHeldBy>(holder);
				if (teleport.HasReceivedTeleport)
				{
					if (flag)
					{
						return;
					}
					teleport.HasReceivedTeleport = false;
				}
				if (teleport.CurrentCooldown > 0f)
				{
					return;
				}
				if (!flag)
				{
					return;
				}
				CItemUndergoingProcess citemUndergoingProcess;
				if (this.<>4__this.Require<CItemUndergoingProcess>(holder.HeldItem, out citemUndergoingProcess) && citemUndergoingProcess.Process != AssetReference.CoolOffProcess)
				{
					return;
				}
				Entity heldItem = holder.HeldItem;
				CItemHolder citemHolder;
				if (!this.<>4__this.Require<CItemHolder>(teleport.Target, out citemHolder))
				{
					return;
				}
				if (this.<>4__this.Has<CHeldBy>(citemHolder.HeldItem))
				{
					return;
				}
				this.<>4__this.Set<CHeldBy>(heldItem, teleport.Target);
				holder.HeldItem = default(Entity);
				teleport.CurrentCooldown = teleport.SendCooldown;
				this.<>4__this.Set<CItemHolder>(teleport.Target, heldItem);
				CConveyTeleport cconveyTeleport;
				if (this.<>4__this.Require<CConveyTeleport>(teleport.Target, out cconveyTeleport))
				{
					cconveyTeleport.HasReceivedTeleport = true;
					this.<>4__this.Set<CConveyTeleport>(teleport.Target, cconveyTeleport);
				}
			}

			// Token: 0x0600018B RID: 395 RVA: 0x0000A47C File Offset: 0x0000867C
			public void ReadFromDisplayClass(ref TeleportItems.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x0600018C RID: 396 RVA: 0x0000A496 File Offset: 0x00008696
			public void WriteToDisplayClass(ref TeleportItems.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0000A4B0 File Offset: 0x000086B0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600018E RID: 398 RVA: 0x0000A4F4 File Offset: 0x000086F4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i), runtimes.runtime_teleport.For(i));
				}
			}

			// Token: 0x0600018F RID: 399 RVA: 0x0000A567 File Offset: 0x00008767
			public void ScheduleTimeInitialize(TeleportItems componentSystem, ref TeleportItems.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000190 RID: 400 RVA: 0x0000A580 File Offset: 0x00008780
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001C1 RID: 449
			public float dt;

			// Token: 0x040001C2 RID: 450
			public TeleportItems <>4__this;

			// Token: 0x040001C3 RID: 451
			private TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001C4 RID: 452
			[NativeDisableUnsafePtrRestriction]
			private unsafe TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001C5 RID: 453
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000DC RID: 220
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000191 RID: 401 RVA: 0x0000A5A1 File Offset: 0x000087A1
				public void ScheduleTimeInitialize(TeleportItems componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_teleport.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000192 RID: 402 RVA: 0x0000A5CC File Offset: 0x000087CC
				public TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TeleportItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_teleport = this.forParameter_teleport.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001C6 RID: 454
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001C7 RID: 455
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x040001C8 RID: 456
				private LambdaParameterValueProvider_IComponentData<CConveyTeleport> forParameter_teleport;

				// Token: 0x020000DD RID: 221
				public struct Runtimes
				{
					// Token: 0x040001C9 RID: 457
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001CA RID: 458
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x040001CB RID: 459
					public LambdaParameterValueProvider_IComponentData<CConveyTeleport>.Runtime runtime_teleport;
				}
			}
		}
	}
}
