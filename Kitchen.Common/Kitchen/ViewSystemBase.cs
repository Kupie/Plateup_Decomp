using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005B6 RID: 1462
	[UpdateInGroup(typeof(ViewSystemsGroup))]
	public abstract class ViewSystemBase : GenericSystemBase
	{
		// Token: 0x06001177 RID: 4471 RVA: 0x000485FC File Offset: 0x000467FC
		public void Rebroadcast(ViewIdentifier id)
		{
			foreach (KeyValuePair<ViewSystemBase.ViewUpdateIdentifier, IViewData> keyValuePair in this.PreviousUpdates)
			{
				if (keyValuePair.Key.Type != MessageType.CreateView && keyValuePair.Key.Identifier == id)
				{
					base.Router.BroadcastUpdate<IViewData>(id, keyValuePair.Value, keyValuePair.Key.Type);
				}
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0004868C File Offset: 0x0004688C
		public virtual void ClearUpdates(ViewIdentifier id)
		{
			this.CachedToRemove.Clear();
			foreach (KeyValuePair<ViewSystemBase.ViewUpdateIdentifier, IViewData> keyValuePair in this.PreviousUpdates)
			{
				if (keyValuePair.Key.Identifier == id)
				{
					this.CachedToRemove.Add(keyValuePair.Key);
				}
			}
			foreach (ViewSystemBase.ViewUpdateIdentifier viewUpdateIdentifier in this.CachedToRemove)
			{
				this.PreviousUpdates.Remove(viewUpdateIdentifier);
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00048754 File Offset: 0x00046954
		protected void SendUpdate<T>(ViewIdentifier id, T update, MessageType type = MessageType.ViewUpdate, int nonce = 0) where T : IViewData
		{
			type = this.DetermineType<T>(type);
			if (type == MessageType.DestroyView)
			{
				this.ClearUpdates(id);
			}
			else
			{
				this.PreviousUpdates[new ViewSystemBase.ViewUpdateIdentifier(id, type, nonce)] = update;
			}
			IViewRouter router = base.Router;
			if (router == null)
			{
				return;
			}
			router.BroadcastUpdate<T>(id, update, type);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000487A4 File Offset: 0x000469A4
		protected MessageType DetermineType<T>(MessageType base_type) where T : IViewData
		{
			if (base_type == MessageType.ViewUpdate && typeof(ISpecificViewData).IsAssignableFrom(typeof(T)))
			{
				return MessageType.SpecificViewUpdate;
			}
			return base_type;
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000ED4 RID: 3796
		private List<ViewSystemBase.ViewUpdateIdentifier> CachedToRemove = new List<ViewSystemBase.ViewUpdateIdentifier>();

		// Token: 0x04000ED5 RID: 3797
		protected Dictionary<ViewSystemBase.ViewUpdateIdentifier, IViewData> PreviousUpdates = new Dictionary<ViewSystemBase.ViewUpdateIdentifier, IViewData>();

		// Token: 0x020005B7 RID: 1463
		protected struct ViewUpdateIdentifier : IEquatable<ViewSystemBase.ViewUpdateIdentifier>
		{
			// Token: 0x0600117D RID: 4477 RVA: 0x000487E5 File Offset: 0x000469E5
			public ViewUpdateIdentifier(ViewIdentifier id, MessageType type, int nonce = 0)
			{
				this.Identifier = id;
				this.Type = type;
				this.Nonce = nonce;
			}

			// Token: 0x0600117E RID: 4478 RVA: 0x000487FC File Offset: 0x000469FC
			public bool Equals(ViewSystemBase.ViewUpdateIdentifier other)
			{
				return this.Identifier.Equals(other.Identifier) && this.Type == other.Type && this.Nonce == other.Nonce;
			}

			// Token: 0x0600117F RID: 4479 RVA: 0x00048830 File Offset: 0x00046A30
			public override bool Equals(object obj)
			{
				if (obj is ViewSystemBase.ViewUpdateIdentifier)
				{
					ViewSystemBase.ViewUpdateIdentifier viewUpdateIdentifier = (ViewSystemBase.ViewUpdateIdentifier)obj;
					return this.Equals(viewUpdateIdentifier);
				}
				return false;
			}

			// Token: 0x06001180 RID: 4480 RVA: 0x00048855 File Offset: 0x00046A55
			public override int GetHashCode()
			{
				return (((this.Identifier.GetHashCode() * 397) ^ (int)this.Type) * 397) ^ this.Nonce;
			}

			// Token: 0x06001181 RID: 4481 RVA: 0x00048882 File Offset: 0x00046A82
			public static bool operator ==(ViewSystemBase.ViewUpdateIdentifier left, ViewSystemBase.ViewUpdateIdentifier right)
			{
				return left.Equals(right);
			}

			// Token: 0x06001182 RID: 4482 RVA: 0x0004888C File Offset: 0x00046A8C
			public static bool operator !=(ViewSystemBase.ViewUpdateIdentifier left, ViewSystemBase.ViewUpdateIdentifier right)
			{
				return !left.Equals(right);
			}

			// Token: 0x04000ED6 RID: 3798
			public ViewIdentifier Identifier;

			// Token: 0x04000ED7 RID: 3799
			public MessageType Type;

			// Token: 0x04000ED8 RID: 3800
			public int Nonce;
		}
	}
}
