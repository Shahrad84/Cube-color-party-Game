using UnityEngine;

public class CubeController : MonoBehaviour
{
    public Material [] materialArray = new Material[11];

    //Renderer renderer;
    //Material material;
    int randomIndex;

    public Texture2D [] textureArray; 

    void Awake()
    {
        SetUnknownColor();
    }

    public void SetRandomColor()
    {
        randomIndex = Random.Range(1, textureArray.Length);
        gameObject.GetComponent<Renderer>().material.SetTexture("_BaseMap", textureArray[randomIndex]);
    }

    public void SetUnknownColor()
    {
        randomIndex = 0;
        gameObject.GetComponent<Renderer>().material.SetTexture("_BaseMap", textureArray[randomIndex]);
    }

    public int get_cube_color_index()
    {
        return randomIndex;
    }
}
