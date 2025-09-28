using UnityEngine;
using UnityEngine.Events;



public class PlayerInventory : MonoBehaviour
{
    AudioManager audioManager;

    public int NumberOfCoins { get; private set; }

    public UnityEvent<PlayerInventory> OnCoinCollected;


    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void CoinCollected()
    {
        audioManager.PlaySFX(audioManager.Coinwin);
        NumberOfCoins++;
        OnCoinCollected.Invoke(this);
    }

    public void ResetCoins()
    {
        NumberOfCoins = 0;
    }
}
