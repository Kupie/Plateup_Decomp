using System;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005DB RID: 1499
	public class SoundSource : BaseSoundSource
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x00049F3A File Offset: 0x0004813A
		public bool IsPlaying
		{
			get
			{
				return this.Audio != null && this.Audio.isPlaying;
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00049F57 File Offset: 0x00048157
		public void Play()
		{
			this.TargetVolume = 1f;
			if (this.Audio == null)
			{
				return;
			}
			if (!this.ShouldLoop || !this.Audio.isPlaying)
			{
				this.Audio.Play();
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00049F93 File Offset: 0x00048193
		public void Stop()
		{
			this.TargetVolume = 0f;
			if (this.Audio == null)
			{
				return;
			}
			if (!this.ShouldLoop)
			{
				this.Audio.Stop();
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00049FC2 File Offset: 0x000481C2
		public void Toggle(bool play)
		{
			if (play)
			{
				this.Play();
				return;
			}
			this.Stop();
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00049FD4 File Offset: 0x000481D4
		public void Configure(SoundCategory cat, AudioClip clip)
		{
			if (!base.gameObject.TryGetComponent<AudioSource>(out this.Audio))
			{
				this.Audio = base.gameObject.AddComponent<AudioSource>();
			}
			this.Category = cat;
			this.Clip = clip;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0004A008 File Offset: 0x00048208
		protected override void Initialise()
		{
			this.Audio.loop = this.ShouldLoop;
			this.Audio.volume = 0f;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0004A02C File Offset: 0x0004822C
		protected virtual void Update()
		{
			if (!base.gameObject.TryGetComponent<AudioSource>(out this.Audio))
			{
				this.Audio = base.gameObject.AddComponent<AudioSource>();
			}
			this._Volume = Mathf.MoveTowards(this._Volume, this.TargetVolume, Time.unscaledDeltaTime / this.TransitionTime);
			this.Volume = this._Volume * this.VolumeMultiplier;
			this.Audio.pitch = this.Pitch;
			if (this.Audio.clip != this.Clip)
			{
				this.Audio.clip = this.Clip;
				this.Audio.Play();
			}
			this.SetVolume();
		}

		// Token: 0x04000F3A RID: 3898
		public float VolumeMultiplier = 1f;

		// Token: 0x04000F3B RID: 3899
		public AudioClip Clip;

		// Token: 0x04000F3C RID: 3900
		public float TransitionTime = 0.5f;

		// Token: 0x04000F3D RID: 3901
		public float TargetVolume;

		// Token: 0x04000F3E RID: 3902
		public bool ShouldLoop = true;

		// Token: 0x04000F3F RID: 3903
		public float Pitch = 1f;

		// Token: 0x04000F40 RID: 3904
		private float _Volume;
	}
}
