using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mkey;

public class MiniGameController : MonoBehaviour
{

    [SerializeField]
    private TextMesh tCurrentShotCount;
    [SerializeField]
    private TextMesh tCurrentPrizeValue;
    [SerializeField]
    private GameObject backButton;
    [SerializeField]
    private AudioClip shotSound;
    [SerializeField]
    private Transform tinContainer;
    [SerializeField]
    private GunShotController gunShotController;

    [SerializeField]
    private ShipController shipController;



    private GuiController MGUI { get { return GuiController.Instance; } }
    private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
    private SoundMaster MSound { get { return SoundMaster.Instance; } }

    private int m_currentShotCount = 0;
    public int CurrentShotCount
    {
        get { return m_currentShotCount; }
        set
        {
            m_currentShotCount = value;
            tCurrentShotCount.text = m_currentShotCount.ToString();

            // if (m_currentShotCount == 0)
            // {
            //     tCurrentShotCount.transform.parent.gameObject.SetActive(false);
            // }
        }
    }
    private int winValue = 0;
    private int prizeValue = 0;
    public int PrizeValue
    {
        get { return prizeValue; }
        set
        {
            prizeValue = value;
            tCurrentPrizeValue.text = "$" + (prizeValue / 100.0).ToString("F2");
        }
    }

    public bool IsBonusGameFinished
    {
        get { return prizeValue == winValue; }
    }
    private List<TinObject> TinObjects = new();

    private Vector3 ballTargetPos;
    private WarningMessController pUp = null;

    private void Start()
    {
        PrizeValue = 0;
        backButton.SetActive(false);

        //makeTins();
    }

    public void SetWinValue(int value)
    {
        winValue = value;
    }

    public void setShotCount(int count)
    {
        CurrentShotCount = count;
    }

    public void makeTins()
    {

        for (int i = 0; i < 3; i++)
        {
            GameObject tinObject = tinContainer.GetChild(i).gameObject;
            tinObject.GetComponent<TinObject>().OnTinShotEvent += OnTinOpenEventHandler;
            tinObject.GetComponent<TinObject>().GunIndex = i;
            TinObjects.Add(tinObject.GetComponent<TinObject>());
        }
    }

    public void disableClick()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject tinObject = tinContainer.GetChild(i).gameObject;
            tinObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
    public void enableClick()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject tinObject = tinContainer.GetChild(i).gameObject;
            tinObject.GetComponent<BoxCollider>().enabled = true;
        }
    }

    public void OnTinOpenEventHandler(TinObject openedTin)
    {
        Debug.LogError("ShipFireCoroutine stress");
        disableClick();
        int rns = UnityEngine.Random.Range(0, winValue - PrizeValue + 1);
        //if (CurrentShotCount == 1) rns = winValue - PrizeValue;

        openedTin.PrizeValue = rns;

        MSound.PlayClip(0, shotSound);

        CurrentShotCount--;

        gunShotController.Shot(openedTin.GunIndex);

        Debug.LogError("ShipFireCoroutine");
        StartCoroutine(ShipFireCoroutine(rns));


    }

    IEnumerator ShipFireCoroutine(int prize)
    {

        yield return new WaitForSeconds(1f);
        enableClick();
        shipController.PlayFireAnim(prize);

        PrizeValue += prize;

        if (IsBonusGameFinished)
        {
            disableClick();

            pUp = MGUI.ShowBonusWinMessage("Congratulations!", "You have Won: $" + (winValue / 100.0).ToString("F2"), 100f, null);

            MPlayer.SetWinCoinsCount(winValue * 10);
            MPlayer.AddCoins(winValue * 10);

            backButton.SetActive(true);
        }
    }


    public bool isExist()
    {
        return CurrentShotCount > 0;
    }

    public void CloseThisWindow()
    {
        pUp.CloseWindow();
        Destroy(gameObject);
    }
}

