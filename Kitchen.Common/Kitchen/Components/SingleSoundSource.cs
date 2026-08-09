using System;

namespace Kitchen.Components
{
	// Token: 0x020005D7 RID: 1495
	public class SingleSoundSource : SoundSource
	{
		// Token: 0x060011D8 RID: 4568 RVA: 0x00049C81 File Offset: 0x00047E81
		protected override void Update()
		{
			base.Update();
			if (this.Audio.isPlaying)
			{
				this.HasPlayed = true;
				return;
			}
			if (this.HasPlayed)
			{
				this.IsComplete = true;
			}
		}

		// Token: 0x04000F2E RID: 3886
		private bool HasPlayed;

		// Token: 0x04000F2F RID: 3887
		public bool IsComplete;
	}
}
