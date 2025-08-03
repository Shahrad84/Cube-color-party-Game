using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Material[] materialArray;
    int colorIndex = 0;
    //public Image colorImg;


    public Texture2D[] textureArray;
    public RawImage rawImg;

    private void Start()
    {
        SetUnknownColor();
    }

    public void DetermineColor()
    {
        colorIndex = Random.Range(1, textureArray.Length);
        rawImg.texture = textureArray[colorIndex];
    }

    public void SetUnknownColor()
    {
        colorIndex = 0;
        rawImg.texture = textureArray[colorIndex];
    }

    public int get_determined_color_index()
    {
        return colorIndex;
    }
}
