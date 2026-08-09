using System;
using System.Collections;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000470 RID: 1136
	public static class Request
	{
		// Token: 0x06000C7E RID: 3198 RVA: 0x00038E41 File Offset: 0x00037041
		public static IEnumerator Snapshot(int cache_id, Action callback)
		{
			while (!PrefabSnapshot.HasSnapshot(cache_id) && Request.RemainingThisFrame <= 0 && Request.LastFrame == Time.frameCount)
			{
				yield return null;
			}
			if (Request.LastFrame != Time.frameCount)
			{
				Request.RemainingThisFrame = 2;
			}
			Request.RemainingThisFrame--;
			Request.LastFrame = Time.frameCount;
			callback();
			yield break;
		}

		// Token: 0x04000BCA RID: 3018
		private static int LastFrame;

		// Token: 0x04000BCB RID: 3019
		private const int MaxPerFrame = 2;

		// Token: 0x04000BCC RID: 3020
		private static int RemainingThisFrame;
	}
}
