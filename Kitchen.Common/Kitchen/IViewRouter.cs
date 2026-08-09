using System;

namespace Kitchen
{
	// Token: 0x0200054D RID: 1357
	public interface IViewRouter
	{
		// Token: 0x06001007 RID: 4103
		void Update();

		// Token: 0x06001008 RID: 4104
		void BroadcastUpdate<T>(ViewIdentifier id, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData;

		// Token: 0x06001009 RID: 4105
		void BroadcastCommand<T>(T update) where T : ICommandUpdate;

		// Token: 0x0600100A RID: 4106
		void Dispose();
	}
}
