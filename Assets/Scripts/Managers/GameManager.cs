//in this context, GameManager will be used for lives, Victory, Game Over, Player Spawn, and Scene Switching; THINGS FOR OVERALL GAME STATE

using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

[DefaultExecutionOrder(-100)]

public class GameManager : MonoBehaviour

{
    //singleton requires understanding of what emmory is being destroyed around you, but it is usefulin its ability to ensure there is one instance of an object. DONT BE DUMB WITH IT
    //it keeps the instance but it forgets  the knowledge of the whole application around it. The knowledge must be updated when changing scenes
    #region Singleton Pattern

    private static GameManager instance;
    //written like this to ensure that when other classes want to pull out the GameManager's instance, they will not be able to set its instance. THe only thing that can set it is the internal static variable
    public static GameManager Instance => instance;


    #endregion

    #region Lives and Score
    //C++ style getter/setter

    //public void SetLives(int currentLives)
    //{
    //    if (currentLives > maxLives)
    //    {
    //        lives = maxLives;
    //    }
    //    else if (currentLives < 0) 
    //    {
    //        lives = 0;
    //        //game over here
    //    }
    //    else if (lives > currentLives)
    //    {
    //        lives = currentLives;
    //        //lost a life - respawn
    //    }
    //}

    //public int GetLives()
    //{
    //    return lives;   
    //}
    public UnityEvent<int> OnLivesChanged = new UnityEvent<int>();
    public UnityEvent OnGameOver = new UnityEvent();
    public int maxLives = 9;
    private int _lives = 3; //internal lives value
    public int lives
    {
        get { return _lives; }
        set
        {
            if (value >= maxLives)
            {
                _lives = maxLives;
            }
            else if (value < 0)
            {
                OnLivesChanged?.Invoke(_lives);
                _lives = 0;
                //game over
                GameOver();
            }
            else if (lives > value)
            {
                _lives = value;
                //respawn
                Respawn();
            }
            else
            {
                _lives = value;
            }
       
            Debug.Log($"Lives were changed to {_lives}");     
            OnLivesChanged?.Invoke(_lives);
        }
    } //finalized life gating

    private int _score;

    public int score
    {
        get { return _score; }
        set
        {
            _score = value;
            Debug.Log($"Lives were changed to {_lives}");
        }
    }
    #endregion

    [SerializeField] private PlayerController playerPreFab;
    private PlayerController playerInstance;
    public PlayerController PlayerInstance => playerInstance;
    private Vector3 currentCheckpoint;

    //EVENT DRIVEN PROGRAMMING: paradigm that allows the flow of the program to be determined by events rather than a linear sequence of instructions
    //event-driven Programming allows us to define events, and trigger these events, and listen to these events from other classes, and the event trigger doesn't care about what's actually listening. All it cares about is triggering its event.
    //what's listening doesn't really care about when the event is triggered, all it cares about is when the event gets triggered, I want to do this
    //in other words, rather than coupling things together, an event is called and something is done. the softly linked classes do not really care about what the other does

    //allows for more flexibility and responsiveness in a program as it can reast to events as they happen rather than waiting for a specific point in code to execute. EVENTS ARE THE BACKBONE OF THE:
    //OBSERVER PATTERN: The subect (object) maintains a list of dependants that will be notified once a specific event occurs. This can decouple the caller from the objects requiring it, because subject does not need to care what the dependants are doing

    //delegates are a type that represents a method/function with a specific parameter list
    //a type that can be used as an action

    //EDP can become spaghetti quickly. TRY TO HAVE A CETRALIZED EVENT HUB THAT ALL LISTENERS REFER TO

  


    public delegate void PlayerStateDelegate(PlayerController player);
    //In English: we are creating a type of delegate that can hold any method that returns nothing and accepts a PlayerController.
    public event PlayerStateDelegate OnPlayerSpawned;
    public event PlayerStateDelegate OnPlayerRespawned;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //Awake happens before the game even starts

    //a good rule of thumb is, in awake, we can add our listeners, and start is when we actually instantiate and run our game.
    void Awake()
    {
        if (instance == null)
        {
            //we are the first GameManager object that has appeared in the game
            instance = this;
            //becomes class that I am
            DontDestroyOnLoad (this);
            return;
        }

        Destroy(gameObject);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            string curSceneName = SceneManager.GetActiveScene().name;
            string sceneToLoad = curSceneName == "Title" ? "Game" : "Title";

            SceneManager.LoadScene(sceneToLoad);
        }
        if((Input.GetKeyDown(KeyCode.J)))
        {
            lives++;
        }
    }

    public void SpawnPlayer (Vector3 pos)
    {
        playerInstance = Instantiate(playerPreFab, pos, Quaternion.identity);
        UpdateCheckpoint(pos);
        OnPlayerSpawned?.Invoke(playerInstance);
    }

    public void UpdateCheckpoint(Vector3 newPos)
    {
        currentCheckpoint = newPos;
    }

    private void GameOver()
    {
        OnGameOver?.Invoke();
        Debug.Log("Game Over Triggered");
        
    }

    private void Respawn()
    {
        playerInstance.transform.position = currentCheckpoint;
        OnPlayerRespawned?.Invoke(playerInstance);
    }
    public void ResetGame()
    {
        _lives = 3;
        _score = 0;
        playerInstance = null;

        OnLivesChanged?.Invoke(_lives);
    }

}
