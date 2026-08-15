using System.Collections;
using UnityEngine;

public class WormyManager : MonoBehaviour
{
    Wormy[] wormies;
    public Transform wormyCamera;

    public static WormyManager singleton;

    private int currentWormy = 0;
    private bool isSwitchingTurn = false;

    void Start()
    {
        if (singleton != null)
        {
            Destroy(gameObject);
            return;
        }

        singleton = this;

        wormies = GameObject.FindObjectsOfType<Wormy>();
        wormyCamera = Camera.main.transform;

        for (int i = 0; i < wormies.Length; i++)
            wormies[i].wormId = i;

        FocusCamera();
    }

    public void NextWorm()
    {
        if (!isSwitchingTurn)
            StartCoroutine(NextWormCoroutine());
    }

    IEnumerator NextWormCoroutine()
    {
        isSwitchingTurn = true;

        yield return new WaitForSeconds(2);

        currentWormy++;
        if (currentWormy >= wormies.Length)
            currentWormy = 0;

        FocusCamera();

        isSwitchingTurn = false;
    }

    void FocusCamera()
    {
        wormyCamera.SetParent(wormies[currentWormy].transform);
        wormyCamera.localPosition = Vector3.back * 10;
    }

    public bool IsMyTurn(int i)
    {
        return i == currentWormy;
    }
}