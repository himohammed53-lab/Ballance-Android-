using System;
using UnityEngine;
using UnityEngine.UI;

namespace MuhamedPatch
{
  // Small helpers; the shapes are drawn in code so no image files are needed
  public static class Ui
  {
    private static Sprite circle, ring, triangle;
    public static Sprite Circle => circle ? circle : (circle = Draw((x, y) => 63 - Mathf.Sqrt(x * x + y * y)));
    public static Sprite Ring => ring ? ring : (ring = Draw((x, y) => 3.5f - Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 59.5f)));
    // Points up
    public static Sprite Triangle => triangle ? triangle : (triangle = Draw((x, y) =>
      Mathf.Min(y + 45, (50 - y) * 0.55f - Mathf.Abs(x))));

    private static Sprite Draw(Func<float, float, float> coverage)
    {
      const int size = 128;
      var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
      tex.wrapMode = TextureWrapMode.Clamp;
      var pixels = new Color32[size * size];
      for (var y = 0; y < size; y++)
        for (var x = 0; x < size; x++)
        {
          var a = Mathf.Clamp01(coverage(x - 63.5f, y - 63.5f) + 0.5f);
          pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
        }
      tex.SetPixels32(pixels);
      tex.Apply();
      return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    public static GameObject Box(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color color, Sprite sprite = null)
    {
      var go = new GameObject(name, typeof(RectTransform), typeof(Image));
      go.transform.SetParent(parent, false);
      var rect = (RectTransform)go.transform;
      rect.anchorMin = rect.anchorMax = anchor;
      // The settings button sits on the bottom edge of the list
      rect.pivot = new Vector2(0.5f, name == "MuhamedCustomize" ? 0 : 0.5f);
      rect.anchoredPosition = pos;
      rect.sizeDelta = size;
      var image = go.GetComponent<Image>();
      image.color = color;
      image.sprite = sprite;
      return go;
    }

    // A picture inside a control: does not catch touches itself
    public static Image Part(Transform parent, Sprite sprite, Vector2 pos, float size, Color color, float angle = 0)
    {
      var go = Box(parent, "Part", new Vector2(0.5f, 0.5f), pos, new Vector2(size, size), color, sprite);
      go.transform.localEulerAngles = new Vector3(0, 0, angle);
      var image = go.GetComponent<Image>();
      image.raycastTarget = false;
      return image;
    }

    public static Text Label(Transform parent, string value)
    {
      var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
      go.transform.SetParent(parent, false);
      var rect = (RectTransform)go.transform;
      rect.anchorMin = Vector2.zero;
      rect.anchorMax = Vector2.one;
      rect.sizeDelta = Vector2.zero;
      var text = go.GetComponent<Text>();
      text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
      text.fontSize = 24;
      text.alignment = TextAnchor.MiddleCenter;
      text.color = Color.white;
      text.text = value;
      text.raycastTarget = false;
      return text;
    }
  }
}
