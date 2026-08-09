using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000A0 RID: 160
	public static class LobbyPositionAnchors
	{
		// Token: 0x04000175 RID: 373
		public static Vector3 Office = new Vector3(-1f, 0f, -3f);

		// Token: 0x04000176 RID: 374
		public static Vector3 Kitchen = new Vector3(-1f, 0f, 7f);

		// Token: 0x04000177 RID: 375
		public static Vector3 Contracts = new Vector3(-3f, 0f, 5f);

		// Token: 0x04000178 RID: 376
		public static Vector3 Garage = new Vector3(-9f, 0f, -3f);

		// Token: 0x04000179 RID: 377
		public static Vector3 Workshop = new Vector3(-6f, 0f, 4f);

		// Token: 0x0400017A RID: 378
		public static Vector3 StartMarker = new Vector3(-8.5f, 0f, -7.5f);

		// Token: 0x0400017B RID: 379
		public static Vector3 Stats = new Vector3(7f, 0f, -4f);

		// Token: 0x0400017C RID: 380
		public static List<Vector3> Bedrooms = new List<Vector3>
		{
			new Vector3(10f, 0f, 6f),
			new Vector3(10f, 0f, 3f),
			new Vector3(10f, 0f, 0f),
			new Vector3(10f, 0f, -3f)
		};
	}
}
