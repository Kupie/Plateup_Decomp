using System;

namespace Kitchen
{
	// Token: 0x02000146 RID: 326
	public struct MenuAction
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		public MenuAction(MainMenuAction action, bool skip_animation = false)
		{
			this.Action = action;
			this.PauseAction = PauseMenuAction.Null;
			this.SkipAnimation = skip_animation;
			this.Target = null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000F902 File Offset: 0x0000DB02
		public MenuAction(PauseMenuAction action)
		{
			this.Action = MainMenuAction.Null;
			this.PauseAction = action;
			this.SkipAnimation = false;
			this.Target = null;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000F920 File Offset: 0x0000DB20
		public static implicit operator MenuAction(MainMenuAction action)
		{
			return new MenuAction(action, false);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000F929 File Offset: 0x0000DB29
		public static implicit operator MenuAction(PauseMenuAction action)
		{
			return new MenuAction(action);
		}

		// Token: 0x04000363 RID: 867
		public MainMenuAction Action;

		// Token: 0x04000364 RID: 868
		public PauseMenuAction PauseAction;

		// Token: 0x04000365 RID: 869
		public bool SkipAnimation;

		// Token: 0x04000366 RID: 870
		public INetworkTarget Target;
	}
}
