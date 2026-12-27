// Project Owner & Creator: Muhamed Alzarqi
// AI Programming Assistant: Claude (Anthropic)
// Created through human-AI collaboration
using System;
using Ballance2.Menu;
using Ballance2.Services.InputManager;
using UnityEngine;
using UnityEngine.UI;

namespace MuhamedPatch
{
  // Full screen customize mode opened from Control Settings
  public static class ControlEditor
  {
    private static GameObject panel;
    private static string selected;
    private static Text info;

    public static void Open(MobileControlSettingsUIControl page)
    {
      if (panel != null) return;
      var canvas = page.GetComponentInParent<Canvas>().rootCanvas;
      panel = new GameObject("MuhamedEditor", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(Image));
      panel.transform.SetParent(canvas.transform, false);
      var rect = (RectTransform)panel.transform;
      rect.anchorMin = Vector2.zero;
      rect.anchorMax = Vector2.one;
      rect.sizeDelta = Vector2.zero;
      var top = panel.GetComponent<Canvas>();
      top.overrideSorting = true;
      top.sortingOrder = 30000;
      panel.GetComponent<Image>().color = new Color(0.25f, 0.28f, 0.36f, 0.97f);
      selected = null;
      Canvas.ForceUpdateCanvases();
      Draw();
    }

    private static void Draw()
    {
      for (var i = panel.transform.childCount - 1; i >= 0; i--)
      {
        var child = panel.transform.GetChild(i).gameObject;
        child.SetActive(false);
        UnityEngine.Object.Destroy(child);
      }
      Controls.Build((RectTransform)panel.transform, true);

      Button(-200, -40, Layout.Joystick ? "MOVE: JOYSTICK" : "MOVE: ARROWS", () => { Layout.Joystick = !Layout.Joystick; selected = null; Draw(); });
      Button(0, -40, "SWAP SIDES", () => { Layout.MoveRight = !Layout.MoveRight; Draw(); });
      Button(200, -40, "RESET", () => { Layout.Reset(); selected = null; Draw(); });
      Button(-200, -100, "SIZE  -", () => Resize(-0.1f));
      Button(0, -100, "SIZE  +", () => Resize(0.1f));
      Button(200, -100, "DONE", Close);
      Button(-200, -160, "OPACITY  -", () => { Layout.Opacity -= 0.1f; Draw(); });
      Button(0, -160, "OPACITY  +", () => { Layout.Opacity += 0.1f; Draw(); });
      var box = Ui.Box(panel.transform, "Info", new Vector2(0.5f, 1), new Vector2(200, -160), new Vector2(190, 52), Color.clear);
      info = Ui.Label(box.transform, Mathf.RoundToInt(Layout.Opacity * 100) + "%");
      var hint = Ui.Box(panel.transform, "Hint", new Vector2(0.5f, 1), new Vector2(0, -215), new Vector2(700, 40), Color.clear);
      Ui.Label(hint.transform, "Drag to move. Touch a button, then SIZE - / +");
    }

    private static void Button(float x, float y, string label, Action click)
    {
      var go = Ui.Box(panel.transform, label, new Vector2(0.5f, 1), new Vector2(x, y), new Vector2(190, 52), new Color(0.1f, 0.1f, 0.14f, 1));
      Ui.Label(go.transform, label);
      EventTriggerListener.Get(go).onClick = _ => click();
    }

    public static void Select(Draggable item)
    {
      selected = item.Id;
      info.text = "Selected: " + selected;
    }

    private static void Resize(float step)
    {
      if (selected == null) { info.text = "Touch a button first"; return; }
      Layout.SetScale(selected, Layout.Scale(selected) + step);
      Draw();
    }

    private static void Close()
    {
      PlayerPrefs.Save();
      UnityEngine.Object.Destroy(panel);
      panel = null;
      Hooks.Rebuild();
    }
  }
}
