using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000525 RID: 1317
	public class ViewStateCommunicator : MonoBehaviour
	{
		// Token: 0x06000F87 RID: 3975 RVA: 0x0004184C File Offset: 0x0003FA4C
		private void Start()
		{
			ViewStateCommunicator.Main = this;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00041854 File Offset: 0x0003FA54
		private void Update()
		{
			this.Popups.RemoveWhere((MonoBehaviour p) => p == null);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00041881 File Offset: 0x0003FA81
		public bool HasPopup()
		{
			return this.Popups.Count > 0;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00041891 File Offset: 0x0003FA91
		public void AddPopup(MonoBehaviour popup)
		{
			this.Popups.Add(popup);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000418A0 File Offset: 0x0003FAA0
		public void RemovePopup(MonoBehaviour popup)
		{
			this.Popups.Remove(popup);
		}

		// Token: 0x04000D2D RID: 3373
		public HashSet<MonoBehaviour> Popups = new HashSet<MonoBehaviour>();

		// Token: 0x04000D2E RID: 3374
		public static ViewStateCommunicator Main;
	}
}
