using System;
using System.Collections.Generic;
using System.Linq;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005ED RID: 1517
	public class ConsentElement : Element
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x0004B48A File Offset: 0x0004968A
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x0004B492 File Offset: 0x00049692
		public bool IsCompleted { get; private set; }

		// Token: 0x06001253 RID: 4691 RVA: 0x0004B49C File Offset: 0x0004969C
		public void Attach(Element element, float pad = 0.25f)
		{
			Bounds boundingBox = element.BoundingBox;
			base.transform.localPosition = new Vector3(boundingBox.center.x, boundingBox.min.y - pad, 0f);
			this.Resize(boundingBox.size.x);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0004B4F4 File Offset: 0x000496F4
		public void Resize(float width)
		{
			Transform transform = this.ProgressBar.transform;
			Vector3 localPosition = transform.localPosition;
			localPosition.x += this.BaseWidth / 2f;
			localPosition.x -= width / 2f;
			transform.localPosition = localPosition;
			this.BaseWidth = width;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0004B54C File Offset: 0x0004974C
		public void Setup(List<PlayerInputData> pids)
		{
			this.Consents = new Dictionary<int, bool>();
			foreach (PlayerInputData playerInputData in pids)
			{
				this.Consents.Add(playerInputData.PlayerID, false);
			}
			this.ProgressBar.Width = 0f;
			this.UpdateTicks();
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0004B5C8 File Offset: 0x000497C8
		public bool GetConsent(int player_id)
		{
			bool flag;
			return this.Consents.TryGetValue(player_id, out flag) && flag;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0004B5E8 File Offset: 0x000497E8
		public void SetPlayers(List<PlayerInputData> pids)
		{
			if (this.Consents == null)
			{
				this.Setup(pids);
			}
			this.ConsentsSwap.Clear();
			foreach (PlayerInputData playerInputData in pids)
			{
				int playerID = playerInputData.PlayerID;
				if (!this.ConsentsSwap.ContainsKey(playerID))
				{
					bool flag;
					if (this.Consents.TryGetValue(playerID, out flag))
					{
						this.ConsentsSwap.Add(playerID, flag);
					}
					else
					{
						this.ConsentsSwap.Add(playerID, false);
					}
				}
			}
			Dictionary<int, bool> consentsSwap = this.ConsentsSwap;
			Dictionary<int, bool> consents = this.Consents;
			this.Consents = consentsSwap;
			this.ConsentsSwap = consents;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0004B6A8 File Offset: 0x000498A8
		public void ClearConsents()
		{
			if (this.Consents == null)
			{
				return;
			}
			foreach (int num in this.Consents.Keys.ToList<int>())
			{
				this.Consents[num] = false;
			}
			this.UpdateTicks();
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0004B71C File Offset: 0x0004991C
		public void SetConsent(int i, bool value)
		{
			if (this.Consents == null)
			{
				return;
			}
			bool flag;
			if (this.Consents.TryGetValue(i, out flag) && flag == value)
			{
				return;
			}
			this.Consents[i] = value;
			this.UpdateTicks();
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0004B75C File Offset: 0x0004995C
		public void SetAllConsents(bool value)
		{
			if (this.Consents == null)
			{
				return;
			}
			foreach (int num in this.Consents.Keys.ToList<int>())
			{
				this.Consents[num] = value;
			}
			this.UpdateTicks();
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x0004B7D0 File Offset: 0x000499D0
		private float GetProgressSpeed()
		{
			if (this.Consents == null)
			{
				return 0f;
			}
			if (this.Consents.Count == 0)
			{
				return -1f;
			}
			bool flag = true;
			bool flag2 = false;
			foreach (KeyValuePair<int, bool> keyValuePair in this.Consents)
			{
				flag &= keyValuePair.Value;
				flag2 |= keyValuePair.Value;
			}
			if (flag)
			{
				return this.FillSpeed;
			}
			if (flag2 && this.Mode == ConsentElement.ConsentMode.AnyRequired)
			{
				return this.PartialFillSpeed;
			}
			return 0f;
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0004B878 File Offset: 0x00049A78
		private void UpdateBar()
		{
			this.ProgressBar.Width = this.BaseWidth * this.Progress;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0004B894 File Offset: 0x00049A94
		private void UpdateTicks()
		{
			foreach (object obj in this.TickHolder)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
			int num = 0;
			foreach (KeyValuePair<int, bool> keyValuePair in this.Consents)
			{
				if (keyValuePair.Value)
				{
					num++;
				}
			}
			Vector3 vector = new Vector3(0.6f, 0f, 0f);
			int num2 = 0;
			foreach (KeyValuePair<int, bool> keyValuePair2 in this.Consents)
			{
				ConsentElementTick consentElementTick = global::UnityEngine.Object.Instantiate<ConsentElementTick>(this.TickTemplate, this.TickHolder, true);
				consentElementTick.transform.localPosition = vector * ((float)(num - 1) * -0.5f) + (float)num2 * vector;
				consentElementTick.gameObject.SetActive(true);
				PlayerInfo playerInfo = Players.Main.Get(keyValuePair2.Key);
				consentElementTick.Setup(playerInfo.Profile.Colour, playerInfo.Index, keyValuePair2.Value);
				if (keyValuePair2.Value)
				{
					num2++;
				}
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0004BA20 File Offset: 0x00049C20
		public void Update()
		{
			float progressSpeed = this.GetProgressSpeed();
			if (progressSpeed <= 0f)
			{
				this.Progress -= 2f * Time.unscaledDeltaTime;
			}
			else
			{
				this.Progress += progressSpeed * Time.unscaledDeltaTime;
			}
			this.IsCompleted = this.Progress >= 1f;
			this.Progress = Mathf.Clamp01(this.Progress);
			this.UpdateBar();
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x0004BA97 File Offset: 0x00049C97
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.BaseWidth, this.ProgressBar.Height, 0f));
			}
		}

		// Token: 0x04000F88 RID: 3976
		[Header("Configuration")]
		public float FillSpeed = 1f;

		// Token: 0x04000F89 RID: 3977
		public float PartialFillSpeed = 0.1f;

		// Token: 0x04000F8A RID: 3978
		public ConsentElement.ConsentMode Mode;

		// Token: 0x04000F8B RID: 3979
		[Header("References")]
		[SerializeField]
		public Rectangle ProgressBar;

		// Token: 0x04000F8C RID: 3980
		[SerializeField]
		public ConsentElementTick TickTemplate;

		// Token: 0x04000F8D RID: 3981
		[SerializeField]
		public Transform TickHolder;

		// Token: 0x04000F8E RID: 3982
		[Header("State")]
		private Dictionary<int, bool> Consents;

		// Token: 0x04000F8F RID: 3983
		private float BaseWidth = 3.14f;

		// Token: 0x04000F90 RID: 3984
		private float Progress;

		// Token: 0x04000F91 RID: 3985
		private Dictionary<int, bool> ConsentsSwap = new Dictionary<int, bool>();

		// Token: 0x020005EE RID: 1518
		public enum ConsentMode
		{
			// Token: 0x04000F94 RID: 3988
			AllRequired,
			// Token: 0x04000F95 RID: 3989
			AnyRequired
		}
	}
}
