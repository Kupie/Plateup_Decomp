using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x020006D6 RID: 1750
	public class TwitchNameList : GenericSystemBase
	{
		// Token: 0x060013A9 RID: 5033 RVA: 0x0005484C File Offset: 0x00052A4C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			if (!base.Has<SPerformSceneTransition>() && !base.Has<SKitchenMarker>())
			{
				base.Clear<TwitchNameList.SHasAskedForReshuffle>();
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000548EC File Offset: 0x00052AEC
		public string GetName(Entity e)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			if (this.AssignedData.TryGetValue(e, out twitchCustomerData))
			{
				return twitchCustomerData.Name;
			}
			return "";
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x00054918 File Offset: 0x00052B18
		private bool GetNewName(Entity e)
		{
			if (this.QueuedNames.Count == 0)
			{
				return false;
			}
			if (this.AssignedData.ContainsKey(e))
			{
				return false;
			}
			this.AssignedData[e] = new TwitchNameList.TwitchCustomerData
			{
				Name = this.QueuedNames.Dequeue()
			};
			return true;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0005496C File Offset: 0x00052B6C
		public void AddData(string name)
		{
			if (name.IsNullOrEmpty())
			{
				return;
			}
			if (this.QueuedNames.Contains(name))
			{
				return;
			}
			this.QueuedNames.Enqueue(name);
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00054994 File Offset: 0x00052B94
		public bool GetOrder(Entity e, out CManualOrder order)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			if (this.AssignedData.TryGetValue(e, out twitchCustomerData) && twitchCustomerData.Name != null)
			{
				order = new CManualOrder
				{
					Index = twitchCustomerData.OrderIndex
				};
				return true;
			}
			order = default(CManualOrder);
			return false;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x000549E0 File Offset: 0x00052BE0
		public bool IsTrick(Entity e)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			return this.AssignedData.TryGetValue(e, out twitchCustomerData) && twitchCustomerData.Name != null && twitchCustomerData.IsTrick;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00054A10 File Offset: 0x00052C10
		public bool IsTreat(Entity e)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			return this.AssignedData.TryGetValue(e, out twitchCustomerData) && twitchCustomerData.Name != null && twitchCustomerData.IsTreat;
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00054A40 File Offset: 0x00052C40
		public int GetBits(Entity e)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			if (this.AssignedData.TryGetValue(e, out twitchCustomerData) && twitchCustomerData.Name != null)
			{
				return twitchCustomerData.BitsTip;
			}
			return 0;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00054A70 File Offset: 0x00052C70
		public void ClearOrder(Entity e)
		{
			TwitchNameList.TwitchCustomerData twitchCustomerData;
			if (this.AssignedData.TryGetValue(e, out twitchCustomerData))
			{
				twitchCustomerData.OrderIndex = 0;
				this.AssignedData[e] = twitchCustomerData;
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00054AA2 File Offset: 0x00052CA2
		public void ClearData()
		{
			this.AssignedData.Clear();
			this.QueuedNames.Clear();
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00054ABC File Offset: 0x00052CBC
		public void SetData(string name, TwitchNameList.TwitchCustomerData data)
		{
			foreach (KeyValuePair<Entity, TwitchNameList.TwitchCustomerData> keyValuePair in this.AssignedData)
			{
				if (keyValuePair.Value.Name == name)
				{
					this.AssignedData[keyValuePair.Key] = data;
					break;
				}
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00054B69 File Offset: 0x00052D69
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TwitchNameList.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00054BA0 File Offset: 0x00052DA0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<TwitchNameList.CAssignName>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001380 RID: 4992
		private Queue<string> QueuedNames = new Queue<string>();

		// Token: 0x04001381 RID: 4993
		private Dictionary<Entity, TwitchNameList.TwitchCustomerData> AssignedData = new Dictionary<Entity, TwitchNameList.TwitchCustomerData>();

		// Token: 0x04001382 RID: 4994
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001383 RID: 4995
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006D7 RID: 1751
		public struct CAssignName : IComponentData
		{
			// Token: 0x04001384 RID: 4996
			public bool IsRequested;

			// Token: 0x04001385 RID: 4997
			public bool IsAssigned;
		}

		// Token: 0x020006D8 RID: 1752
		public struct TwitchCustomerData
		{
			// Token: 0x04001386 RID: 4998
			public string Name;

			// Token: 0x04001387 RID: 4999
			public int BitsTip;

			// Token: 0x04001388 RID: 5000
			public Color Color;

			// Token: 0x04001389 RID: 5001
			public int OrderIndex;

			// Token: 0x0400138A RID: 5002
			public bool IsTrick;

			// Token: 0x0400138B RID: 5003
			public bool IsTreat;
		}

		// Token: 0x020006D9 RID: 1753
		public struct SHasAskedForReshuffle : IComponentData
		{
		}

		// Token: 0x020006DA RID: 1754
		public struct CReshuffleNameList : IComponentData
		{
		}

		// Token: 0x020006DB RID: 1755
		public struct CResetNameList : IComponentData
		{
		}

		// Token: 0x020006DC RID: 1756
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060013B8 RID: 5048 RVA: 0x00054C03 File Offset: 0x00052E03
			public void OriginalLambdaBody(Entity e, ref TwitchNameList.CAssignName request)
			{
				this.hostInstance.<OnUpdate>b__7_0(e, ref request);
			}

			// Token: 0x060013B9 RID: 5049 RVA: 0x00054C18 File Offset: 0x00052E18
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060013BA RID: 5050 RVA: 0x00054C5C File Offset: 0x00052E5C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_request.For(i));
				}
			}

			// Token: 0x060013BB RID: 5051 RVA: 0x00054CC0 File Offset: 0x00052EC0
			public void ScheduleTimeInitialize(TwitchNameList componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060013BC RID: 5052 RVA: 0x00054CD8 File Offset: 0x00052ED8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400138C RID: 5004
			public TwitchNameList hostInstance;

			// Token: 0x0400138D RID: 5005
			private TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400138E RID: 5006
			[NativeDisableUnsafePtrRestriction]
			private unsafe TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400138F RID: 5007
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020006DD RID: 1757
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060013BD RID: 5053 RVA: 0x00054CF9 File Offset: 0x00052EF9
				public void ScheduleTimeInitialize(TwitchNameList componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_request.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060013BE RID: 5054 RVA: 0x00054D18 File Offset: 0x00052F18
				public TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TwitchNameList.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_request = this.forParameter_request.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001390 RID: 5008
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001391 RID: 5009
				private LambdaParameterValueProvider_IComponentData<TwitchNameList.CAssignName> forParameter_request;

				// Token: 0x020006DE RID: 1758
				public struct Runtimes
				{
					// Token: 0x04001392 RID: 5010
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001393 RID: 5011
					public LambdaParameterValueProvider_IComponentData<TwitchNameList.CAssignName>.Runtime runtime_request;
				}
			}
		}
	}
}
