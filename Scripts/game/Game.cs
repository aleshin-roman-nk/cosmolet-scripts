using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

public class Game : MonoBehaviour
{
    [SerializeField] private Bank bank;
    [SerializeField] private GamePage gamePage;
    [SerializeField] private GameOverPage gameOverPage;
    [SerializeField] private LoaderView engineStartPage;
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private Player player;
    [SerializeField] private PlayerSessionStats playerSessionStats;
    [SerializeField] private AdvController adv;
    
    public event Action Exit;
    
    private bool _subscribed = false;
    
    public async Task Enter(ShipPlayDataDto obj)
    {
        gameOverPage.ForceHide();
        
        if (!_subscribed)
        {
            player.ShipDestoyed += PlayerShipDestoyed;
            _subscribed = true;   
        }

        gameObject.SetActive(true);
        gamePage.Show();

        playerSessionStats.ResetSession();

        await waitForEngineStart();
        
        await player.PutShip(obj);
        
        levelGenerator.StartGame();
        player.Go();
    }

    private Task waitForEngineStart()
    {
        var tcs = new TaskCompletionSource<bool>();
        StartCoroutine(startEngine(() => tcs.SetResult(true)));
        return tcs.Task;
    }
    
    private IEnumerator startEngine(Action a)
    {
        engineStartPage.gameObject.SetActive(true);

        yield return engineStartPage.StartEngine();
        
        engineStartPage.gameObject.SetActive(false);
        
        a?.Invoke();
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
        gamePage.Hide();
    }
    
    private void PlayerShipDestoyed()
    {
        // player.StopShip();
        // levelGenerator.StopGame();
        // gameObject.SetActive(false);
        // Exit?.Invoke();
        
        // We are going to enter the garage, so we do not need to show adv twice in a row.
        //adv.ShowAdvInterstitial(() => { StartCoroutine(destroyShipRoutine()); });
        StartCoroutine(gameOverRoutine());
    }
    
    private IEnumerator gameOverRoutine()
    {
        bank.AddCoins(playerSessionStats.SessionMoney);
        
        gameOverPage.UpdateTraveledScores(playerSessionStats.TraveledDistance);
        gameOverPage.UpdateMoney(playerSessionStats.SessionMoney);
        gameOverPage.UpdateRankReward(playerSessionStats.TraveledDistance);
        yield return StartCoroutine(gameOverPage.ShowModalRoutine());
        
        player.StopShip();
        levelGenerator.StopGame();
        yield return null; // Wait until the next frame
        Exit?.Invoke();  
        gameObject.SetActive(false);
        gamePage.Hide();
    }
}
