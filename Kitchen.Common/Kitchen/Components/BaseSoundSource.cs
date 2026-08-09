using System;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005DA RID: 1498
	[RequireComponent(typeof(AudioSource))]
	public abstract class BaseSoundSource : MonoBehaviour
	{
		// Token: 0x060011E1 RID: 4577 RVA: 0x00049EB4 File Offset: 0x000480B4
		private void Start()
		{
			if (!base.gameObject.TryGetComponent<AudioSource>(out this.Audio))
			{
				this.Audio = base.gameObject.AddComponent<AudioSource>();
			}
			this.Initialise();
			this.Audio.ignoreListenerPause = true;
			this.Audio.ignoreListenerVolume = true;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00049F03 File Offset: 0x00048103
		private void Update()
		{
			this.SetVolume();
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00049F0B File Offset: 0x0004810B
		protected virtual void SetVolume()
		{
			this.Audio.mute = VolumeManagement.SoundIsPaused;
			this.Audio.volume = this.Volume * VolumeManagement.GetVolume(this.Category);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x000034D0 File Offset: 0x000016D0
		protected virtual void Initialise()
		{
		}

		// Token: 0x04000F37 RID: 3895
		public SoundCategory Category;

		// Token: 0x04000F38 RID: 3896
		protected AudioSource Audio;

		// Token: 0x04000F39 RID: 3897
		protected float Volume;
	}
}
