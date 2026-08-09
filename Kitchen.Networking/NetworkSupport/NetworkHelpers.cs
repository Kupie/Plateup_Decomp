using System;
using Platforms;

namespace Kitchen.NetworkSupport
{
	// Token: 0x0200001F RID: 31
	public static class NetworkHelpers
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00002C92 File Offset: 0x00000E92
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002C9E File Offset: 0x00000E9E
		public static NetworkPermissions CurrentNetworkPermissions
		{
			get
			{
				return Platform.Current.CurrentNetworkPermissions;
			}
			set
			{
				Platform.Current.CurrentNetworkPermissions = value;
			}
		}
	}
}
