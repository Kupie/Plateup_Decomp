using System;
using KitchenData;
using Platforms;

namespace Kitchen
{
	// Token: 0x020004D5 RID: 1237
	public static class GlobalLocalisationExtensions
	{
		// Token: 0x06000E50 RID: 3664 RVA: 0x0003DBC8 File Offset: 0x0003BDC8
		public static string Name(this GlobalLocalisation gl, NetworkPermissions perm)
		{
			string text;
			switch (perm)
			{
			case NetworkPermissions.Private:
				text = gl["MENU_PERMISSION_PRIVATE"];
				break;
			case NetworkPermissions.InviteOnly:
				text = gl["MENU_PERMISSION_INVITE_ONLY"];
				break;
			case NetworkPermissions.Open:
				text = gl["MENU_PERMISSION_OPEN"];
				break;
			default:
				text = "?";
				break;
			}
			return text;
		}
	}
}
