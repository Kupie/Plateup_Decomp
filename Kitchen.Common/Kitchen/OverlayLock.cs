using System;
using Controllers;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200015E RID: 350
	public class OverlayLock : MonoBehaviour
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x00011668 File Offset: 0x0000F868
		private void Update()
		{
			if (Platform.Current == null)
			{
				return;
			}
			if (!Platform.Current.ShouldPauseWhenNotFocused)
			{
				return;
			}
			if (PlatformSettings.IsEditor)
			{
				return;
			}
			if (this.Lock != default(InputLock.Lock))
			{
				if (Platform.Current.GameHasFocus)
				{
					InputSourceIdentifier.DefaultInputSource.GlobalLock.ReleaseLock(this.Lock);
					this.Lock = default(InputLock.Lock);
					return;
				}
			}
			else if (!Platform.Current.GameHasFocus)
			{
				this.Lock = InputSourceIdentifier.DefaultInputSource.GlobalLock.NewLock(PlayerLockState.PauseAndLockMenu);
			}
		}

		// Token: 0x040003C0 RID: 960
		private InputLock.Lock Lock;
	}
}
