// Project Owner & Creator: Muhamed Alzarqi
// AI Programming Assistant: Claude (Anthropic)
// Created through human-AI collaboration
using UnityEngine;

namespace MuhamedPatch
{
  // Saved player choices. Positions are remembered separately for each side.
  public static class Layout
  {
    public static bool Joystick
    {
      get => PlayerPrefs.GetInt("mp_joy", 1) == 1;
      set => PlayerPrefs.SetInt("mp_joy", value ? 1 : 0);
    }
    public static bool MoveRight
    {
      get => PlayerPrefs.GetInt("mp_right", 1) == 1;
      set => PlayerPrefs.SetInt("mp_right", value ? 1 : 0);
    }
    public static float Opacity
    {
      get => PlayerPrefs.GetFloat("mp_alpha", 1f);
      set => PlayerPrefs.SetFloat("mp_alpha", Mathf.Clamp(value, 0.2f, 1f));
    }

    private static string Key(string id) => "mp_" + id + (MoveRight ? "_R" : "_L");
    public static float Scale(string id) => PlayerPrefs.GetFloat("mp_" + id + "_s", 1f);
    public static void SetScale(string id, float s) => PlayerPrefs.SetFloat("mp_" + id + "_s", Mathf.Clamp(s, 0.5f, 2f));

    // Position of the centre, measured from the bottom left corner
    public static Vector2 Position(string id, float width)
    {
      var k = Key(id);
      if (PlayerPrefs.HasKey(k + "x"))
        return new Vector2(PlayerPrefs.GetFloat(k + "x") * width, PlayerPrefs.GetFloat(k + "y"));
      var right = MoveRight;
      var moveX = right ? width - 226 : 226;
      var camX = right ? 200 : width - 200;
      switch (id)
      {
        case "joy":
        case "pad": return new Vector2(moveX, 202);
        case "eye": return new Vector2(camX, 262);
        case "camL": return new Vector2(camX - 57, 169);
        default: return new Vector2(camX + 57, 169);
      }
    }
    public static void SetPosition(string id, Vector2 p, float width)
    {
      var k = Key(id);
      PlayerPrefs.SetFloat(k + "x", p.x / width);
      PlayerPrefs.SetFloat(k + "y", p.y);
    }

    public static void Reset()
    {
      foreach (var id in new[] { "joy", "pad", "eye", "camL", "camR" })
      {
        foreach (var side in new[] { "_R", "_L" })
        {
          PlayerPrefs.DeleteKey("mp_" + id + side + "x");
          PlayerPrefs.DeleteKey("mp_" + id + side + "y");
        }
        PlayerPrefs.DeleteKey("mp_" + id + "_s");
      }
      PlayerPrefs.DeleteKey("mp_alpha");
    }
  }
}
