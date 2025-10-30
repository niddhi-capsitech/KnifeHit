using UnityEngine;
using System.Collections;

public class WoodController : MonoBehaviour
{
    public int rotationSpeed;
    private GameManager gameManager;

    public float shakeAmount = 20f;
    public float shakeSpeed = 8f;

    public float durationSpeed = 0.2f;
    private bool isShaking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // random rotating speed of wood
        do
        {
            rotationSpeed = Random.Range(-150, 150);
        } while (rotationSpeed > -10 && rotationSpeed < 10);

        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // rotate the wood in z direction
        if (gameManager.isGameActive)
        {
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        }
    }

    public void WoodShake()
    {
        if (!isShaking)
        {
            StartCoroutine(StartShake());
        }
    }

    IEnumerator StartShake()
    {
        isShaking = true;

        Quaternion originalRotation = transform.rotation;

        float duration = 0;

        while (duration < durationSpeed)
        {
            duration += Time.deltaTime * shakeSpeed;
            float rotate = Mathf.Sin(duration *  200) * shakeAmount;
            transform.rotation = originalRotation * Quaternion.Euler(0f, rotate, 0f);
            yield return null;
        }
        transform.rotation = originalRotation;
        isShaking = false;
    }
}
