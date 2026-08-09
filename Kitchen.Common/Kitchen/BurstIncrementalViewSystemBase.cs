using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace Kitchen
{
	// Token: 0x020005B9 RID: 1465
	public abstract class BurstIncrementalViewSystemBase<T> : ViewSystemBase where T : struct, IViewData, IViewData.ICheckForChanges<T>
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual MessageType MessageType
		{
			get
			{
				return MessageType.ViewUpdate;
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00048900 File Offset: 0x00046B00
		protected BurstIncrementalViewSystemBase<T>.BurstContext GetContext()
		{
			return new BurstIncrementalViewSystemBase<T>.BurstContext
			{
				PreviousViewUpdates = this.PreviousViewUpdates,
				NewViewUpdates = this.NewViewUpdates
			};
		}

		// Token: 0x06001188 RID: 4488
		protected abstract void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<T>.BurstContext bctx);

		// Token: 0x06001189 RID: 4489 RVA: 0x00048930 File Offset: 0x00046B30
		protected sealed override void OnUpdate()
		{
			this.NewViewUpdates.Clear();
			this.PopulateNewViewUpdates(this.GetContext());
			foreach (ValueTuple<ViewIdentifier, T, int> valueTuple in this.NewViewUpdates)
			{
				this.PreviousViewUpdates[new BurstIncrementalViewSystemBase<T>.ViewIdentifierKey(valueTuple.Item1, valueTuple.Item3)] = valueTuple.Item2;
				base.SendUpdate<T>(valueTuple.Item1, valueTuple.Item2, this.MessageType, 0);
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000489D0 File Offset: 0x00046BD0
		public override void ClearUpdates(ViewIdentifier id)
		{
			this.CachedToRemove.Clear();
			foreach (KeyValue<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey, T> keyValue in this.PreviousViewUpdates)
			{
				if (keyValue.Key.View == id)
				{
					this.CachedToRemove.Add(keyValue.Key);
				}
			}
			foreach (BurstIncrementalViewSystemBase<T>.ViewIdentifierKey viewIdentifierKey in this.CachedToRemove)
			{
				this.PreviousViewUpdates.Remove(viewIdentifierKey);
			}
			base.ClearUpdates(id);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x00048A9C File Offset: 0x00046C9C
		public static void ProposeUpdate(NativeList<ValueTuple<ViewIdentifier, T>> new_updates, NativeHashMap<ViewIdentifier, T> old_updates, ViewIdentifier linked_view, T view_data)
		{
			T t;
			if (old_updates.TryGetValue(linked_view, out t) && !t.IsChangedFrom(view_data))
			{
				return;
			}
			ValueTuple<ViewIdentifier, T> valueTuple = new ValueTuple<ViewIdentifier, T>(linked_view, view_data);
			new_updates.Add(in valueTuple);
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x00048AD7 File Offset: 0x00046CD7
		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (this.PreviousViewUpdates.IsCreated)
			{
				this.PreviousViewUpdates.Dispose();
			}
			if (this.NewViewUpdates.IsCreated)
			{
				this.NewViewUpdates.Dispose();
			}
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x000488F8 File Offset: 0x00046AF8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000ED9 RID: 3801
		protected NativeHashMap<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey, T> PreviousViewUpdates = new NativeHashMap<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey, T>(128, Allocator.Persistent);

		// Token: 0x04000EDA RID: 3802
		protected NativeList<ValueTuple<ViewIdentifier, T, int>> NewViewUpdates = new NativeList<ValueTuple<ViewIdentifier, T, int>>(Allocator.Persistent);

		// Token: 0x04000EDB RID: 3803
		private List<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey> CachedToRemove = new List<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey>();

		// Token: 0x020005BA RID: 1466
		public struct ViewIdentifierKey : IEquatable<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey>
		{
			// Token: 0x0600118F RID: 4495 RVA: 0x00048B3F File Offset: 0x00046D3F
			public ViewIdentifierKey(ViewIdentifier view, int nonce)
			{
				this.View = view;
				this.Nonce = nonce;
			}

			// Token: 0x06001190 RID: 4496 RVA: 0x00048B4F File Offset: 0x00046D4F
			public bool Equals(BurstIncrementalViewSystemBase<T>.ViewIdentifierKey other)
			{
				return this.View.Equals(other.View) && this.Nonce == other.Nonce;
			}

			// Token: 0x06001191 RID: 4497 RVA: 0x00048B74 File Offset: 0x00046D74
			public override bool Equals(object obj)
			{
				if (obj is BurstIncrementalViewSystemBase<T>.ViewIdentifierKey)
				{
					BurstIncrementalViewSystemBase<T>.ViewIdentifierKey viewIdentifierKey = (BurstIncrementalViewSystemBase<T>.ViewIdentifierKey)obj;
					return this.Equals(viewIdentifierKey);
				}
				return false;
			}

			// Token: 0x06001192 RID: 4498 RVA: 0x00048B99 File Offset: 0x00046D99
			public override int GetHashCode()
			{
				return (int)math.hash(new int2(this.View.Identifier, this.Nonce));
			}

			// Token: 0x04000EDC RID: 3804
			public ViewIdentifier View;

			// Token: 0x04000EDD RID: 3805
			public int Nonce;
		}

		// Token: 0x020005BB RID: 1467
		protected struct BurstContext
		{
			// Token: 0x06001193 RID: 4499 RVA: 0x00048BB8 File Offset: 0x00046DB8
			public void ProposeUpdate(ViewIdentifier linked_view, T view_data, int nonce = 0)
			{
				T t;
				if (this.PreviousViewUpdates.TryGetValue(new BurstIncrementalViewSystemBase<T>.ViewIdentifierKey(linked_view, nonce), out t) && !t.IsChangedFrom(view_data))
				{
					return;
				}
				ValueTuple<ViewIdentifier, T, int> valueTuple = new ValueTuple<ViewIdentifier, T, int>(linked_view, view_data, nonce);
				this.NewViewUpdates.Add(in valueTuple);
			}

			// Token: 0x04000EDE RID: 3806
			public NativeHashMap<BurstIncrementalViewSystemBase<T>.ViewIdentifierKey, T> PreviousViewUpdates;

			// Token: 0x04000EDF RID: 3807
			public NativeList<ValueTuple<ViewIdentifier, T, int>> NewViewUpdates;
		}
	}
}
