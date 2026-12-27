// Project Owner & Creator: Muhamed Alzarqi
// AI Programming Assistant: Claude (Anthropic)
// Created through human-AI collaboration
using System.Reflection;
using Ballance2.Game;
using Ballance2.Game.GamePlay;
using Ballance2.Menu;
using Ballance2.Services;
using Ballance2.Services.InputManager;
using UnityEngine;
using UnityEngine.UI;

namespace MuhamedPatch
{
  public static class Hooks
  {
    private const string Key = "control.keypad";
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    // Start of GamePlayManager._InitAndStart: drop a ball left active from before the restart
    public static void BeforeStart(GamePlayManager game)
    {
      game.BallManager.SetControllingStatus(BallControlStatus.NoControl);
    }

    // End of BallManager._FlushCurrentBallAllStatus: the camera must track the controlled ball
    public static void FixCamera(BallManager balls)
    {
      if (balls.GetControllingStatus() != BallControlStatus.Control || balls.CurrentBall == null) return;
      var cam = GamePlayManager.Instance.CamManager;
      if (cam.Target != balls.CurrentBall.transform)
      {
        cam.SetTarget(balls.CurrentBall.transform, true);
        cam.SetCamFollow(true);
      }
    }

    // End of GamePlayUIControl.ReBuildMobileKeyPad: in-game arrows/joystick button
    public static void AddToggle(GamePlayUIControl ui)
    {
      var field = typeof(GamePlayUIControl).GetField("_CurrentMobileKeyPad", Any);
      var value = field.GetValue(ui);
      var parent = value is GameObject go ? go.transform : ((Component)value).transform;
      MakeButton(parent, "JOY / ARROWS", new Vector2(0.5f, 1), new Vector2(0, -10), _ => Change(true, false));
    }

    // End of MobileControlSettingsUIControl.Start: side swap, in settings only
    public static void AddSwap(MobileControlSettingsUIControl page)
    {
      Text label = null;
      label = MakeButton(page.ScrollView.transform, SideText(), new Vector2(0.5f, 0), Vector2.zero, _ =>
      {
        Change(false, true);
        label.text = SideText();
      });
    }

    private static string SideText()
    {
      var current = Settings().GetString(Key, "BaseCenter");
      var side = current == "BaseCenter" ? "BOTH" : current.EndsWith("Left") ? "LEFT" : "RIGHT";
      return "SWAP SIDES (MOVE: " + side + ")";
    }

    private static GameSettingsActuator Settings()
    {
      return GameSettingsManager.GetSettings(GamePackageManager.SYSTEM_PACKAGE_NAME);
    }

    private static void Change(bool toggleStick, bool swapSides)
    {
      var settings = Settings();
      var current = settings.GetString(Key, "BaseCenter");
      var joy = current.StartsWith("BaseJoy");
      var right = !current.EndsWith("Left");
      if (toggleStick) joy = !joy;
      if (swapSides) right = !right;
      settings.SetString(Key, (joy ? "BaseJoy" : "Base") + (right ? "Right" : "Left"));

      var ui = GamePlayUIControl.Instance;
      if (ui == null || GamePlayManager.Instance == null) return;
      var balls = GamePlayManager.Instance.BallManager;
      balls.KeyStateForward = balls.KeyStateBack = balls.KeyStateLeft = balls.KeyStateRight = false;
      balls.FlushBallPush();
      typeof(GamePlayUIControl).GetMethod("ReBuildMobileKeyPad", Any).Invoke(ui, null);
    }

    private static Text MakeButton(Transform parent, string label, Vector2 anchor, Vector2 pos, EventTriggerListener.GameObjectDelegate onClick)
    {
      var go = new GameObject("MuhamedButton", typeof(RectTransform), typeof(Image));
      go.transform.SetParent(parent, false);
      var rect = (RectTransform)go.transform;
      rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
      rect.anchoredPosition = pos;
      rect.sizeDelta = new Vector2(360, 60);
      go.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);

      var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
      textGo.transform.SetParent(go.transform, false);
      var textRect = (RectTransform)textGo.transform;
      textRect.anchorMin = Vector2.zero;
      textRect.anchorMax = Vector2.one;
      textRect.sizeDelta = Vector2.zero;
      var text = textGo.GetComponent<Text>();
      text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
      text.fontSize = 24;
      text.alignment = TextAnchor.MiddleCenter;
      text.color = Color.white;
      text.text = label;

      EventTriggerListener.Get(go).onClick = onClick;
      return text;
    }
  }
}
