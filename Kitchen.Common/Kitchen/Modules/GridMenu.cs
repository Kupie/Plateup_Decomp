using System;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000636 RID: 1590
	public abstract class GridMenu
	{
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060013AB RID: 5035 RVA: 0x000505EC File Offset: 0x0004E7EC
		// (remove) Token: 0x060013AC RID: 5036 RVA: 0x00050624 File Offset: 0x0004E824
		public event Action<GridMenuConfig> OnRequestMenu = delegate
		{
		};

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060013AD RID: 5037 RVA: 0x0005065C File Offset: 0x0004E85C
		// (remove) Token: 0x060013AE RID: 5038 RVA: 0x00050694 File Offset: 0x0004E894
		public event Action<object> OnRequest = delegate
		{
		};

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060013AF RID: 5039 RVA: 0x000506CC File Offset: 0x0004E8CC
		// (remove) Token: 0x060013B0 RID: 5040 RVA: 0x00050704 File Offset: 0x0004E904
		public event Action OnGoBack = delegate
		{
		};

		// Token: 0x060013B1 RID: 5041 RVA: 0x00050739 File Offset: 0x0004E939
		public bool HandleInteraction(InputState state)
		{
			return this.Grid.HandleInteraction(state);
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00050747 File Offset: 0x0004E947
		public void Destroy()
		{
			this.Grid.Destroy();
			this.Panel.Destroy();
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0005075F File Offset: 0x0004E95F
		protected void RequestNewMenu(GridMenuConfig cfg)
		{
			this.OnRequestMenu(cfg);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0005076D File Offset: 0x0004E96D
		protected void RequestGoBack()
		{
			this.OnGoBack();
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0005077A File Offset: 0x0004E97A
		protected void Request(object obj)
		{
			this.OnRequest(obj);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00050788 File Offset: 0x0004E988
		public int SelectedIndex()
		{
			return this.Grid.Modules.IndexOf(this.Grid.Selected);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000507A5 File Offset: 0x0004E9A5
		public void SelectByIndex(int index)
		{
			if (index >= 0 && index < this.Grid.Modules.Count)
			{
				this.Grid.Select(this.Grid.Modules[index].Module);
			}
		}

		// Token: 0x04001084 RID: 4228
		public ModuleGrid Grid;

		// Token: 0x04001088 RID: 4232
		public Transform Container;

		// Token: 0x04001089 RID: 4233
		public int Player;

		// Token: 0x0400108A RID: 4234
		public PanelElement Panel;
	}
}
