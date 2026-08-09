using System;

namespace Kitchen
{
	// Token: 0x020005B8 RID: 1464
	public abstract class IncrementalViewSystemBase<T> : ViewSystemBase where T : IViewData, IViewData.ICheckForChanges<T>
	{
		// Token: 0x06001183 RID: 4483 RVA: 0x0004889C File Offset: 0x00046A9C
		protected virtual void SendUpdate(ViewIdentifier id, T update, MessageType type = MessageType.ViewUpdate, int nonce = 0)
		{
			type = base.DetermineType<T>(type);
			ViewSystemBase.ViewUpdateIdentifier viewUpdateIdentifier = new ViewSystemBase.ViewUpdateIdentifier(id, type, nonce);
			IViewData viewData;
			if (this.PreviousUpdates.TryGetValue(viewUpdateIdentifier, out viewData) && viewData is T)
			{
				T t = (T)((object)viewData);
				if (!t.IsChangedFrom(update))
				{
					return;
				}
			}
			base.SendUpdate<T>(id, update, type, nonce);
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x000488F8 File Offset: 0x00046AF8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
