using System;

namespace KitchenData
{
	// Token: 0x020000E4 RID: 228
	public static class MenuPhaseExtensions
	{
		// Token: 0x06000252 RID: 594 RVA: 0x0000A564 File Offset: 0x00008764
		public static MenuPhase Next(this MenuPhase phase)
		{
			switch (phase)
			{
			case MenuPhase.Starter:
				return MenuPhase.Main;
			case MenuPhase.Main:
				return MenuPhase.Dessert;
			case MenuPhase.Dessert:
				return MenuPhase.Complete;
			case MenuPhase.Complete:
				return MenuPhase.Complete;
			}
			return MenuPhase.Complete;
		}
	}
}
