using System;
using KitchenData;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000610 RID: 1552
	public class PlayerElement : Element
	{
		// Token: 0x060012F5 RID: 4853 RVA: 0x0004DD74 File Offset: 0x0004BF74
		private void Update()
		{
			if (this.AnimationStartTime != 0f)
			{
				float num = Time.time - this.AnimationStartTime;
				float num2 = this.MovementCurve.Evaluate(num);
				if (num2 >= 1f)
				{
					base.Position = this.AnimationEnd;
					this.AnimationStartTime = 0f;
					return;
				}
				base.Position = this.AnimationStart + (this.AnimationEnd - this.AnimationStart) * num2;
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0004DDF0 File Offset: 0x0004BFF0
		public void MoveAnimated(Vector2 position)
		{
			if (this.AnimationStartTime != 0f && (this.AnimationEnd - position).sqrMagnitude < 0.01f)
			{
				return;
			}
			this.HasBeenPositioned = true;
			this.AnimationStartTime = Time.time;
			this.AnimationStart = base.Position;
			this.AnimationEnd = position;
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0004DE4C File Offset: 0x0004C04C
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.Panel.transform.localScale.x, this.Panel.transform.localScale.y, 0f));
			}
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0004DEA0 File Offset: 0x0004C0A0
		public void SetJoinPrompt()
		{
			this.SetMessage(GameData.Main.GlobalLocalisation["JOIN_PROMPT"]);
			if (this.Polygon != null)
			{
				this.Polygon.gameObject.SetActive(false);
			}
			this.SetJoinProgress(0f);
			this.SetColour(Color.gray);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0004DEFC File Offset: 0x0004C0FC
		public void SetPeer(string name)
		{
			this.IsPeerNotPlayer = true;
			this.SetName(name, "");
			this.SetColour(new Color(0.11764706f, 0.1764706f, 0.48235294f));
			this.SetJoinProgress(0f);
			if (this.Polygon != null)
			{
				this.Polygon.gameObject.SetActive(false);
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0004DF60 File Offset: 0x0004C160
		public void SetPlayer(int id)
		{
			PlayerInfo playerInfo = Players.Main.Get(id);
			this.IsPeerNotPlayer = false;
			this.SetName(playerInfo.PrimaryName, playerInfo.SecondaryName);
			this.SetColour(playerInfo.Profile.Colour);
			this.SetJoinProgress(playerInfo.JoinProgress);
			this.PromptSwapper.TargetPlayerIndex = id;
			this.SetPolygon(playerInfo.Index, playerInfo.Profile.Colour);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0004DFD4 File Offset: 0x0004C1D4
		public void SetMessage(string message)
		{
			if (this.Polygon != null)
			{
				this.Polygon.gameObject.SetActive(false);
			}
			if (this.NameLabel != null)
			{
				this.NameLabel.text = message;
			}
			if (this.UsernameLabel != null)
			{
				this.UsernameLabel.text = "";
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0004E038 File Offset: 0x0004C238
		public void SetName(string row1, string row2)
		{
			if (string.IsNullOrEmpty(row1))
			{
				row1 = "";
			}
			if (this.NameLabel != null)
			{
				this.NameLabel.text = row1;
			}
			if (this.UsernameLabel != null)
			{
				this.UsernameLabel.text = row2;
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0004E088 File Offset: 0x0004C288
		public void SetColour(Color color)
		{
			if (this.Panel != null)
			{
				base.MemoryManagerHandle.Register<Material>(this.Panel.material).SetColor("_Highlight", color);
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0004E0C8 File Offset: 0x0004C2C8
		public void SetJoinProgress(float progress)
		{
			if (this.JoinBar == null)
			{
				return;
			}
			progress = (progress - PlayerInfoManager.DisplayJoinGrace) / (1f - PlayerInfoManager.DisplayJoinGrace);
			if (progress < 0f)
			{
				this.JoinBar.gameObject.SetActive(false);
				return;
			}
			this.JoinBar.gameObject.SetActive(true);
			this.JoinBar.End = new Vector3(Mathf.Clamp01(progress), 0f, 0f);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0004E144 File Offset: 0x0004C344
		public void SetPolygon(int sides, Color c)
		{
			if (this.Polygon != null)
			{
				this.Polygon.gameObject.SetActive(true);
				RegularPolygon polygon = this.Polygon;
				int num;
				switch (sides)
				{
				case 0:
					num = 10;
					break;
				case 1:
					num = 3;
					break;
				case 2:
					num = 4;
					break;
				default:
					num = 6;
					break;
				}
				polygon.Sides = num;
				this.Polygon.Roundness = ((sides == 0) ? 1f : 0.25f);
				this.Polygon.Radius = ((this.Polygon.Sides == 3) ? 0.4f : 0.3f);
				Color color = c;
				color.a = 0.75f;
				this.Polygon.Color = color;
			}
		}

		// Token: 0x0400101C RID: 4124
		public TextMeshPro NameLabel;

		// Token: 0x0400101D RID: 4125
		public TextMeshPro UsernameLabel;

		// Token: 0x0400101E RID: 4126
		public Renderer Panel;

		// Token: 0x0400101F RID: 4127
		public Line JoinBar;

		// Token: 0x04001020 RID: 4128
		public RegularPolygon Polygon;

		// Token: 0x04001021 RID: 4129
		public bool IsPeerNotPlayer;

		// Token: 0x04001022 RID: 4130
		public bool HasBeenPositioned;

		// Token: 0x04001023 RID: 4131
		[SerializeField]
		private SwapOutDefaultButtonPrompt PromptSwapper;

		// Token: 0x04001024 RID: 4132
		[SerializeField]
		private AnimationCurve MovementCurve;

		// Token: 0x04001025 RID: 4133
		private Vector2 AnimationEnd;

		// Token: 0x04001026 RID: 4134
		private Vector2 AnimationStart;

		// Token: 0x04001027 RID: 4135
		private float AnimationStartTime;
	}
}
