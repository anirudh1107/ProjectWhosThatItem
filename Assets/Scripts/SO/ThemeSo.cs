using UnityEngine;

[CreateAssetMenu(fileName = "ThemeSo", menuName = "CustomUI/ThemeSo")]
public class ThemeSo : ScriptableObject
{
    [Header("Primary")]
    public Color bgPrimary;
    public Color textPrimary;

    [Header("Secondary")]
    public Color bgSecondary;
    public Color textSecondary;

    [Header("Tertiary")]
    public Color bgTertiary;
    public Color textTertiary;

    [Header("Other")]
    public Color other;
    
}
