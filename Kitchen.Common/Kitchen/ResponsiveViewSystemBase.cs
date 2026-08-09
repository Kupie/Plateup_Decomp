using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x020005BC RID: 1468
	[Serializable]
	public abstract class ResponsiveViewSystemBase<TView, TResp> : IncrementalViewSystemBase<TView>, IHandleStateUpdates where TView : IViewData, IViewData.ICheckForChanges<TView> where TResp : IResponseData
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00048583 File Offset: 0x00046783
		public Type HandleType
		{
			get
			{
				return typeof(TResp);
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00048C04 File Offset: 0x00046E04
		public void HandleStateUpdate(ViewIdentifier view_source, IResponseData status)
		{
			if (status is TResp)
			{
				TResp tresp = (TResp)((object)status);
				this.Updates.Add(new KeyValuePair<ViewIdentifier, TResp>(view_source, tresp));
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00048C34 File Offset: 0x00046E34
		protected bool ApplyUpdates(ViewIdentifier identifier, Action<TResp> act, bool only_final_update = false)
		{
			bool flag = false;
			for (int i = this.Updates.Count - 1; i >= 0; i--)
			{
				KeyValuePair<ViewIdentifier, TResp> keyValuePair = this.Updates[i];
				if (keyValuePair.Key == identifier)
				{
					act(keyValuePair.Value);
					flag = true;
					if (only_final_update)
					{
						break;
					}
				}
			}
			this.ClearUpdates(identifier);
			return flag;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00048C91 File Offset: 0x00046E91
		protected void ClearUpdates()
		{
			this.Updates.Clear();
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00048CA0 File Offset: 0x00046EA0
		protected new void ClearUpdates(ViewIdentifier id)
		{
			this.Updates.RemoveAll((KeyValuePair<ViewIdentifier, TResp> i) => i.Key == id);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00048CE5 File Offset: 0x00046EE5
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000EE0 RID: 3808
		protected List<KeyValuePair<ViewIdentifier, TResp>> Updates = new List<KeyValuePair<ViewIdentifier, TResp>>();
	}
}
