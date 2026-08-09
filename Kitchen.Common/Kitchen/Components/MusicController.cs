using System;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005D0 RID: 1488
	public class MusicController : MonoBehaviour
	{
		// Token: 0x060011BF RID: 4543 RVA: 0x000496F0 File Offset: 0x000478F0
		private void Update()
		{
			if (GameInfo.CurrentScene != SceneType.Kitchen)
			{
				if (GameInfo.CurrentScene != SceneType.Null)
				{
					this.Source.Stop();
				}
				return;
			}
			if (GameInfo.IsPreparationTime != this.IsPlayingNight)
			{
				this.IsPlayingNight = GameInfo.IsPreparationTime;
				if (this.IsPlayingNight)
				{
					this.Source.RequestOutro();
					return;
				}
				this.Source.PlayNewTrack(false);
			}
		}

		// Token: 0x04000F0A RID: 3850
		public MusicSource Source;

		// Token: 0x04000F0B RID: 3851
		public bool IsPlayingNight;
	}
}
