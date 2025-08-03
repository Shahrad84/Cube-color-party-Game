using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
using System.Linq;

public class EventController : MonoBehaviour
{

    public GameObject cubePrefab;
    public GameObject Player;
    public GameObject tempCam;
    public GameObject ui;
    GameObject[,] cubeArray;


    float cubeSize;
    public int gridSize = 20;
    public float delayBetweenCubes = 0.007f; // Adjust for smoothness
    public int round;
    int global_color_index;

    public Text round_UI_txt;
    public Text gameStatus_UI_txt;
    public RawImage colorImg;

    void Start()
    {
        ui.GetComponent<UIManager>().SetUnknownColor();
        round = 0;
        cubeArray = new GameObject[gridSize, gridSize];
        cubeSize = cubePrefab.transform.localScale.x;


        StartCoroutine(GenerateGrid());
    }

    IEnumerator GenerateGrid()
    {
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                cubeArray[i, j] = Instantiate(cubePrefab, new Vector3(i, 0, j), Quaternion.identity);
                cubeArray[i, j].transform.position = new Vector3(cubeSize * i, 0, cubeSize * j);
                yield return new WaitForSeconds(delayBetweenCubes); // Spread load
            }
        }

        PreparePlayer();
    }

    void PreparePlayer()
    {
        Destroy(tempCam);
        Player.SetActive(true);
        StartCoroutine(PrepareForNextRound());
    }

    IEnumerator PrepareForNextRound()
    {
        colorImg.gameObject.SetActive(false);


        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                cubeArray[i, j].GetComponent<CubeController>().SetUnknownColor();

                if (!cubeArray[i, j].activeInHierarchy)
                {
                    cubeArray[i, j].SetActive(true);
                    yield return new WaitForSeconds(delayBetweenCubes);
                }
            }
        }

        StartCoroutine(StartRound());
    }

    IEnumerator StartRound()
    {
        round++;
        round_UI_txt.text = "Round " + round.ToString();
        colorImg.gameObject.SetActive(true);
        ui.GetComponent<UIManager>().SetUnknownColor();
        global_color_index = 0;

        yield return StartCoroutine(InverseCount());
        gameStatus_UI_txt.text = "Go";
        yield return new WaitForSeconds(0.6f);

        ui.GetComponent<UIManager>().DetermineColor();
        global_color_index = ui.GetComponent<UIManager>().get_determined_color_index();

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                cubeArray[i, j].GetComponent<CubeController>().SetRandomColor();
            }
        }

        yield return StartCoroutine(InverseCount());
        gameStatus_UI_txt.text = "";
        StartCoroutine(Destroy_cubes_with_diffrent_colors());
    }

    IEnumerator InverseCount()
    {
        for (int i = 3; i > 0; i--)
        {
            gameStatus_UI_txt.text = i.ToString();
            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator Destroy_cubes_with_diffrent_colors()
    {
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                if (cubeArray[i, j].GetComponent<CubeController>().get_cube_color_index() != global_color_index)
                {
                    cubeArray[i, j].SetActive(false);
                }
            }
        }

        yield return new WaitForSeconds(0.8f);

        StartCoroutine(PrepareForNextRound());
    }

}
