using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public Rigidbody playerRb;
    private float speed = 895f;

    private bool isCollidedWithWood = false;
    private bool isCollidedWithKnife = false;

    private float xRange = 84;
    private float yRange = 150;

    private GameManager gameManager;
    private int pointValue = 10;
    private int cakeValue = 1;
    private int cakePointValue = 5;

    private KnifeRemaining knifeRemaining;
    private bool gameStarted = false;

    public AudioClip crashSound;
    public AudioClip knifeCrashSound;
    public AudioClip cakePointSound;

    private float knifeSoundIntensity = 0.5f;
    private float cakeSoundIntensity = 1.0f;

    private float wait = 1.5f;
    private bool isBonus = false;

    private WoodController woodController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();

        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        knifeRemaining = GameObject.Find("Remaining Knife").GetComponent<KnifeRemaining>();
        woodController = GameObject.Find("Wood").GetComponent<WoodController>();

    }

    // Update is called once per frame
    void Update()
    {
        //Destroy knife if they get outside of the background. 
        if(transform.position.x < -xRange || transform.position.x > xRange || transform.position.y < -yRange || transform.position.y > yRange )
        {
            Destroy(gameObject);
        }

        // adding upward force to knife when user clicks on mouse.
        if (Input.GetMouseButtonDown(0) && !isCollidedWithWood && gameManager.isGameActive)
        {
            gameManager.PlaySound(crashSound, 0.5f);
            Destroy(knifeRemaining.transform.GetChild(0).gameObject);

            if (!gameStarted)
            {
                gameStarted = true;
                gameManager.gameInstructionText.gameObject.SetActive(false);
            }

            playerRb.AddForce(Vector3.up * speed, ForceMode.Impulse);

            knifeRemaining.GetKnife();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Wood"))
        {
            //avoid colliding again.
            if (isCollidedWithWood)
            {
                return;
            }

            isCollidedWithWood = true;

            //the weapons gets child of wood
            transform.parent = collision.gameObject.transform;

            //the weapons gets fixed with wooden target
            FixedJoint fixedJoint = gameObject.AddComponent<FixedJoint>();
            fixedJoint.connectedBody = collision.rigidbody;

            gameManager.UpdateScore(pointValue);

            woodController.WoodShake();

            // if knife is available then only knife will spawn
            if (knifeRemaining.isKnifeAvailable)
            {
                gameManager.SpawnWeapon();
            }
            else if(!isCollidedWithKnife && !knifeRemaining.isKnifeAvailable)
            {
                gameManager.LevelComplete();
            }
           
        }

        else if (collision.gameObject.CompareTag("Knife"))
        {
            isCollidedWithKnife = true;
            gameManager.PlaySound(knifeCrashSound, knifeSoundIntensity);
            gameManager.GameOver();
            Debug.Log("Game Over");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Destroy cake when knife hits it.
        if (other.CompareTag("Cake"))
        {
            gameManager.PlaySound(cakePointSound, cakeSoundIntensity);
            Destroy(other.gameObject);

            gameManager.UpdateScore(cakePointValue);
            gameManager.UpdateCakeScore(cakeValue);

            if (!isBonus)
            {
                StartCoroutine(BonusDisplay());
            }
        }
    }

    IEnumerator BonusDisplay()
    {
        isBonus = true;
        gameManager.bonusText.gameObject.SetActive(true);
        yield return new WaitForSeconds(wait);

        isBonus = false;
        gameManager.bonusText.gameObject.SetActive(false);
    }
}
