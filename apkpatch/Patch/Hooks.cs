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

    // End of GamePlayUIControl.ReBuildMobileKeyPad: replace the original keypad with ours
    public static void BuildControls(GamePlayUIControl ui)
    {
      var field = typeof(GamePlayUIControl).GetField("_CurrentMobileKeyPad", Any);
      var value = field.GetValue(ui);
      var root = value is GameObject go ? go.transform : ((Component)value).transform;
      for (var i = 0; i < root.childCount; i++)
        root.GetChild(i).gameObject.SetActive(false);
      Controls.Build((RectTransform)root, false);
    }

    // End of MobileControlSettingsUIControl.Start: one button in Control Settings
    public static void AddSettings(MobileControlSettingsUIControl page)
    {
      var go = Ui.Box(page.ScrollView.transform, "MuhamedCustomize", new Vector2(0.5f, 0), Vector2.zero,
        new Vector2(380, 60), new Color(0.1f, 0.1f, 0.15f, 0.9f));
      Ui.Label(go.transform, "CUSTOMIZE CONTROLS");
      EventTriggerListener.Get(go).onClick = _ => ControlEditor.Open(page);
    }

    public static void Rebuild()
    {
      var ui = GamePlayUIControl.Instance;
      if (ui == null || GamePlayManager.Instance == null) return;
      var balls = GamePlayManager.Instance.BallManager;
      balls.KeyStateForward = balls.KeyStateBack = balls.KeyStateLeft = balls.KeyStateRight = false;
      balls.FlushBallPush();
      typeof(GamePlayUIControl).GetMethod("ReBuildMobileKeyPad", Any).Invoke(ui, null);
    }
  }
}
