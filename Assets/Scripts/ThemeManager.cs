using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public SpriteRenderer ballSpriteRenderer;
    public Sprite[] ballSkins;

    private int currentThemeIndex = -1;

    public void CheckScore(int score)
    {
        int newThemeIndex = -1;

        if (score >= 600)
        {
            int loopedIndex = ((score - 600) / 50) % ballSkins.Length;
            newThemeIndex = loopedIndex;
        }
        else if (score >= 550) newThemeIndex = 11;
        else if (score >= 500) newThemeIndex = 10;
        else if (score >= 450) newThemeIndex = 9;
        else if (score >= 400) newThemeIndex = 8;
        else if (score >= 350) newThemeIndex = 7;
        else if (score >= 300) newThemeIndex = 6;
        else if (score >= 250) newThemeIndex = 5;
        else if (score >= 200) newThemeIndex = 4;
        else if (score >= 150) newThemeIndex = 3;
        else if (score >= 100) newThemeIndex = 2;
        else if (score >= 50) newThemeIndex = 1;
        else newThemeIndex = 0;

        if (newThemeIndex != currentThemeIndex)
        {
            currentThemeIndex = newThemeIndex;
            ApplyTheme(currentThemeIndex);
        }
    }

    void ApplyTheme(int index)
    {
        if (ballSkins != null && index < ballSkins.Length)
        {
            AdjustSpriteScale(ballSpriteRenderer, ballSkins[index]);
            ballSpriteRenderer.sprite = ballSkins[index];
        }
    }

    private void AdjustSpriteScale(SpriteRenderer targetRenderer, Sprite newSprite)
    {
        if (targetRenderer.sprite == null)
        {
            targetRenderer.transform.localScale = Vector3.one;
            return;
        }

        Vector2 oldSize = targetRenderer.sprite.bounds.size;
        Vector2 newSize = newSprite.bounds.size;

        if (newSize.x == 0 || newSize.y == 0)
        {
            return;
        }

        float scaleX = (oldSize.x * targetRenderer.transform.localScale.x) / newSize.x;
        float scaleY = (oldSize.y * targetRenderer.transform.localScale.y) / newSize.y;
        float uniformScale = (scaleX + scaleY) / 2f;

        targetRenderer.transform.localScale = new Vector3(uniformScale, uniformScale, targetRenderer.transform.localScale.z);
    }
}
