using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x02000560 RID: 1376
	public class SplitRouter : IViewRouter
	{
		// Token: 0x06001069 RID: 4201 RVA: 0x0004518C File Offset: 0x0004338C
		public SplitRouter()
		{
			this.Destinations = new List<IViewRouter>();
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x000034D0 File Offset: 0x000016D0
		public void Dispose()
		{
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000034D0 File Offset: 0x000016D0
		public void Update()
		{
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0004519F File Offset: 0x0004339F
		public void AddDestination(IViewRouter destination)
		{
			this.Destinations.Add(destination);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000451B0 File Offset: 0x000433B0
		public void BroadcastUpdate<T>(ViewIdentifier e, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
			foreach (IViewRouter viewRouter in this.Destinations)
			{
				viewRouter.BroadcastUpdate<T>(e, data, type);
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00045204 File Offset: 0x00043404
		public void BroadcastCommand<T>(T update) where T : ICommandUpdate
		{
			foreach (IViewRouter viewRouter in this.Destinations)
			{
				viewRouter.BroadcastCommand<T>(update);
			}
		}

		// Token: 0x04000DC9 RID: 3529
		private List<IViewRouter> Destinations;
	}
}
