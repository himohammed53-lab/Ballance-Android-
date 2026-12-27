// Project Owner & Creator: Muhamed Alzarqi
// AI Programming Assistant: Claude (Anthropic)
// Created through human-AI collaboration
using Ballance2.Game.GamePlay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MuhamedPatch
{
  public static class Controls
  {
    private static readonly Color Dark = new Color(0.12f, 0.12f, 0.16f, 0.75f);

    // Creates the controls inside a full screen rect. With editing=true they only move and resize.
    public static void Build(RectTransform parent, bool editing)
    {
      var holder = new GameObject("MuhamedControls", typeof(RectTransform), typeof(CanvasGroup));
      holder.transform.SetParent(parent, false);
      var rect = (RectTransform)holder.transform;
      rect.anchorMin = Vector2.zero;
      rect.anchorMax = Vector2.one;
      rect.sizeDelta = Vector2.zero;
      holder.GetComponent<CanvasGroup>().alpha = Layout.Opacity;
      var width = parent.rect.width;

      if (Layout.Joystick) Make(rect, "joy", 220, width, editing);
      else Make(rect, "pad", 220, width, editing);
      Make(rect, "eye", 80, width, editing);
      Make(rect, "camL", 96, width, editing);
      Make(rect, "camR", 96, width, editing);
    }

    private static void Make(RectTransform holder, string id, float size, float width, bool editing)
    {
      var background = id == "joy" ? new Color(0.12f, 0.12f, 0.16f, 0.45f) : Dark;
      var go = Ui.Box(holder, id, Vector2.zero, Layout.Position(id, width), new Vector2(size, size), background, Ui.Circle);
      var t = go.transform;
      t.localScale = Vector3.one * Layout.Scale(id);
      Ui.Part(t, Ui.Ring, Vector2.zero, size, Color.white);

      UnityEngine.UI.Image knob = null;
      if (id == "joy" || id == "pad")
      {
        for (var i = 0; i < 4; i++)
        {
          var dir = Quaternion.Euler(0, 0, i * 90) * Vector2.up;
          Ui.Part(t, Ui.Triangle, dir * (size * 0.37f), size * (id == "joy" ? 0.13f : 0.22f), Color.white, i * 90);
        }
        if (id == "joy") knob = Ui.Part(t, Ui.Circle, Vector2.zero, size * 0.42f, new Color(0.96f, 0.96f, 0.98f, 0.95f));
      }
      else if (id == "eye")
      {
        var lid = Ui.Part(t, Ui.Ring, Vector2.zero, size * 0.6f, Color.white);
        lid.transform.localScale = new Vector3(1, 0.55f, 1);
        Ui.Part(t, Ui.Circle, Vector2.zero, size * 0.18f, Color.white);
      }
      else
        Ui.Part(t, Ui.Triangle, Vector2.zero, size * 0.55f, Color.white, id == "camL" ? 90 : -90);

      if (editing)
        go.AddComponent<Draggable>().Id = id;
      else
      {
        var control = go.AddComponent<TouchControl>();
        control.Id = id;
        control.Knob = knob;
      }
    }
  }

  public class TouchControl : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
  {
    public string Id;
    public UnityEngine.UI.Image Knob;
    private int finger;
    private bool held;

    public void OnPointerDown(PointerEventData e)
    {
      if (held) return;
      held = true;
      finger = e.pointerId;
      var game = GamePlayManager.Instance;
      var canCamera = game.BallManager.CanControllCamera;
      if (Id == "eye") { if (canCamera) game.CamManager.RotateUp(true); }
      else if (Id == "camL") { if (canCamera) game.CamManager.RotateLeft(); }
      else if (Id == "camR") { if (canCamera) game.CamManager.RotateRight(); }
      else Move(e);
    }

    public void OnDrag(PointerEventData e)
    {
      if (held && e.pointerId == finger && (Id == "joy" || Id == "pad")) Move(e);
    }

    public void OnPointerUp(PointerEventData e)
    {
      if (held && e.pointerId == finger) Release();
    }

    // Hidden or destroyed while touched: never leave the ball being pushed
    private void OnDisable()
    {
      if (held) Release();
    }

    private void Move(PointerEventData e)
    {
      var rect = (RectTransform)transform;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out var local);
      var value = Vector2.ClampMagnitude((local - rect.rect.center) / (rect.rect.width * 0.35f), 1);
      var balls = GamePlayManager.Instance.BallManager;
      if (Id == "joy")
      {
        Knob.rectTransform.anchoredPosition = value * (rect.rect.width * 0.29f);
        balls.SetBallPushValue(value.x, value.y);
      }
      else
      {
        balls.KeyStateRight = value.x > 0.38f;
        balls.KeyStateLeft = value.x < -0.38f;
        balls.KeyStateForward = value.y > 0.38f;
        balls.KeyStateBack = value.y < -0.38f;
        balls.FlushBallPush();
      }
    }

    private void Release()
    {
      held = false;
      var game = GamePlayManager.Instance;
      if (Knob != null) Knob.rectTransform.anchoredPosition = Vector2.zero;
      if (game == null) return;
      var balls = game.BallManager;
      if (Id == "eye") game.CamManager.RotateUp(false);
      else if (Id == "joy") balls.SetBallPushValue(0, 0);
      else if (Id == "pad")
      {
        balls.KeyStateForward = balls.KeyStateBack = balls.KeyStateLeft = balls.KeyStateRight = false;
        balls.FlushBallPush();
      }
    }
  }

  public class Draggable : MonoBehaviour, IPointerDownHandler, IDragHandler
  {
    public string Id;
    private Vector2 offset;

    private Vector2 Pointer(PointerEventData e)
    {
      var parent = (RectTransform)transform.parent;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position, e.pressEventCamera, out var local);
      return local - parent.rect.min;
    }

    public void OnPointerDown(PointerEventData e)
    {
      ControlEditor.Select(this);
      offset = ((RectTransform)transform).anchoredPosition - Pointer(e);
    }

    public void OnDrag(PointerEventData e)
    {
      var area = ((RectTransform)transform.parent).rect;
      var p = Pointer(e) + offset;
      p.x = Mathf.Clamp(p.x, 40, area.width - 40);
      p.y = Mathf.Clamp(p.y, 40, area.height - 40);
      ((RectTransform)transform).anchoredPosition = p;
      Layout.SetPosition(Id, p, area.width);
    }
  }
}
