using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using SimpleJson;

namespace Game
{
	// Token: 0x020003E7 RID: 999
	public class LoginDialog : Dialog
	{
		// Token: 0x060021B0 RID: 8624 RVA: 0x0012F358 File Offset: 0x0012D558
		public LoginDialog()
		{
			base.Size = new Vector2(600f, 320f);
			this.HorizontalAlignment = WidgetAlignment.Center;
			this.VerticalAlignment = WidgetAlignment.Center;
			RectangleWidget rectangleWidget = new RectangleWidget
			{
				FillColor = new Color(0, 0, 0, 255),
				OutlineColor = new Color(128, 128, 128, 128),
				OutlineThickness = 2f
			};
			this.Children.Add(rectangleWidget);
			this.Children.Add(this.MainView);
			this.MainView.Children.Add(this.Tip);
			this.MainView.Children.Add(this.makeTextBox("账号:"));
			this.MainView.Children.Add(this.makeTextBox("密码:"));
			this.MainView.Children.Add(this.makeButton());
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0012F4B4 File Offset: 0x0012D6B4
		public void OnFail(Exception ex)
		{
			this.LoginBtn.Text = "登录";
			DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, "登录失败:" + ex.Message, LanguageControl.Ok, null, delegate(MessageDialogButton <p0>)
			{
				DialogsManager.HideAllDialogs();
			}));
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0012F518 File Offset: 0x0012D718
		public void OnSuccess(byte[] result)
		{
			this.LoginBtn.Text = "登录";
			StreamReader streamReader = new StreamReader(new MemoryStream(result));
			JsonObject json = (JsonObject)SimpleJson.DeserializeObject(streamReader.ReadToEnd());
			int code = int.Parse(json["code"].ToString());
			string msg = json["msg"].ToString();
			if (code == 200)
			{
				JsonObject data = (JsonObject)json["data"];
				SettingsManager.CommunityAccessUser = this.AccountInput.Text;
				SettingsManager.CommunityAccessToken = data["accessToken"].ToString();
				SettingsManager.OnlineAccessToken = ModsManager.GetMd5(this.AccountInput.Text + this.PasswordInput.Text);
				SettingsManager.CommunityNickName = data["nickName"].ToString();
				SettingsManager.ScpboxUserInfo = string.Empty;
				SettingsManager.ScpboxUserInfo = SettingsManager.ScpboxUserInfo + "昵称：" + data["nickName"].ToString();
				SettingsManager.ScpboxUserInfo = SettingsManager.ScpboxUserInfo + "\n账号：" + data["user"].ToString();
				SettingsManager.ScpboxUserInfo = SettingsManager.ScpboxUserInfo + "\n登录时间：" + data["loginTime"].ToString();
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Ok, "登录成功:" + data["nickName"].ToString(), LanguageControl.Ok, null, delegate(MessageDialogButton <p0>)
				{
					DialogsManager.HideAllDialogs();
				}));
				return;
			}
			this.Tip.Text = msg;
			DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Ok, "登录失败:" + msg, LanguageControl.Ok, null, delegate(MessageDialogButton <p0>)
			{
				DialogsManager.HideAllDialogs();
			}));
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0012F710 File Offset: 0x0012D910
		public Widget makeTextBox(string title)
		{
			CanvasWidget canvasWidget = new CanvasWidget
			{
				Margin = new Vector2(10f)
			};
			RectangleWidget rectangleWidget = new RectangleWidget
			{
				FillColor = Color.Black,
				OutlineColor = Color.White
			};
			StackPanelWidget stack = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				VerticalAlignment = WidgetAlignment.Center
			};
			LabelWidget label = new LabelWidget
			{
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Center,
				Text = title,
				Size = new Vector2(80f, -1f)
			};
			TextBoxWidget textBox = new TextBoxWidget
			{
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Center,
				Color = new Color(255, 255, 255),
				Margin = new Vector2(4f, 0f),
				Size = new Vector2(float.PositiveInfinity, 80f)
			};
			if (title == "账号:")
			{
				this.AccountInput = textBox;
			}
			if (title == "密码:")
			{
				this.PasswordInput = textBox;
			}
			stack.Children.Add(label);
			stack.Children.Add(canvasWidget);
			canvasWidget.Children.Add(rectangleWidget);
			canvasWidget.Children.Add(textBox);
			return stack;
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x0012F848 File Offset: 0x0012DA48
		public Widget makeButton()
		{
			StackPanelWidget stack = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				Margin = new Vector2(0f, 10f),
				HorizontalAlignment = WidgetAlignment.Center
			};
			this.LoginBtn = new BevelledButtonWidget
			{
				Size = new Vector2(160f, 60f),
				Margin = new Vector2(4f, 0f),
				Text = "登陆"
			};
			this.RegBtn = new BevelledButtonWidget
			{
				Size = new Vector2(160f, 60f),
				Margin = new Vector2(4f, 0f),
				Text = "注册"
			};
			this.CancelBtn = new BevelledButtonWidget
			{
				Size = new Vector2(160f, 60f),
				Margin = new Vector2(4f, 0f),
				Text = "取消"
			};
			stack.Children.Add(this.LoginBtn);
			stack.Children.Add(this.RegBtn);
			stack.Children.Add(this.CancelBtn);
			return stack;
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x0012F974 File Offset: 0x0012DB74
		public override void Update()
		{
			if (this.LoginBtn.IsClicked)
			{
				this.LoginBtn.Text = "登录中...";
				Dictionary<string, string> par = new Dictionary<string, string>
				{
					{
						"user",
						this.AccountInput.Text
					},
					{
						"pass",
						this.PasswordInput.Text
					}
				};
				WebManager.Post("https://m.schub.top/com/api/login", par, null, new MemoryStream(), new CancellableProgress(), new Action<byte[]>(this.OnSuccess), new Action<Exception>(this.OnFail));
			}
			if (this.RegBtn.IsClicked)
			{
				WebBrowserManager.LaunchBrowser("www.schub.top/reg");
			}
			if (this.CancelBtn.IsClicked)
			{
				DialogsManager.HideAllDialogs();
			}
		}

		// Token: 0x04001747 RID: 5959
		public StackPanelWidget MainView = new StackPanelWidget
		{
			Direction = LayoutDirection.Vertical,
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Near,
			Margin = new Vector2(10f, 10f)
		};

		// Token: 0x04001748 RID: 5960
		public BevelledButtonWidget LoginBtn;

		// Token: 0x04001749 RID: 5961
		public BevelledButtonWidget RegBtn;

		// Token: 0x0400174A RID: 5962
		public BevelledButtonWidget CancelBtn;

		// Token: 0x0400174B RID: 5963
		public TextBoxWidget AccountInput;

		// Token: 0x0400174C RID: 5964
		public TextBoxWidget PasswordInput;

		// Token: 0x0400174D RID: 5965
		public LabelWidget Tip = new LabelWidget
		{
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Near,
			Size = new Vector2(-1f, 48f)
		};
	}
}
