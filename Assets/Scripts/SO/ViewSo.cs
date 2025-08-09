using UnityEngine;

[CreateAssetMenu(menuName = "CustomUI/ViewSo", fileName = "ViewSo")]
public class ViewSo : ScriptableObject
{
    public ThemeSo themeSo;
    public RectOffset padding;
    public float spacing;
}
