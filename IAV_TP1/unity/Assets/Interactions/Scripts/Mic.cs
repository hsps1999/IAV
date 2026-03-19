using UnityEngine;
using UnityEngine.Windows.Speech;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using TMPro;


public class Mic : MonoBehaviour
{
    private Dictionary<string, Action> keywordsAction = new Dictionary<string, Action>();
    private KeywordRecognizer keywordRecognizer;

    [SerializeField] private float speed = 3f;        // Velocidade do movimento
    [SerializeField] private float smoothTime = 0.3f; // Velocidade suavizada
    [SerializeField] private float turnSpeed = 180f;
    [SerializeField] private float turnAngle = 35f;
    [SerializeField] private TextMeshProUGUI keysCount;
    [SerializeField] private GameObject keyPanel;
    [SerializeField] private GameObject finalMessage;

    [SerializeField] private List<Key> keys;
    private Key nearestKey;

    public AudioSpectrum radio;
    public float interactionDistance = 3f;
    private Door currentDoor;

    private Animator playerAnimator;
    private Vector3 targetPosition; // Posicao para a qual o player se vai mover
    private Vector3 velocity;       // Velocidade atual

    private bool canPlay, isTurning, isWalking = false, tvActivated = false;
    private float targetRotation;

    private TVCtrl television = null;

    void Start()
    {
        targetPosition = transform.position;
        playerAnimator = GetComponent<Animator>();
        keyPanel.SetActive(false);

        keywordsAction.Add("left", StartTurningLeft);
        keywordsAction.Add("right", StartTurningRight);
        keywordsAction.Add("go", Move);
        keywordsAction.Add("open", Open);
        keywordsAction.Add("play", PlayRadio);
        keywordsAction.Add("pick", PickupKey);
        keywordsAction.Add("turn", TurnAround);
        keywordsAction.Add("lights on", LightsOn);
        keywordsAction.Add("get out", GetOut);
        keywordsAction.Add("tv on", TurnTV);

        keywordRecognizer = new KeywordRecognizer(keywordsAction.Keys.ToArray());
        keywordRecognizer.OnPhraseRecognized += OnKeywordsRecognized;
        keywordRecognizer.Start();
    }

    private void OnKeywordsRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log("Keyword: " + args.text);
        keywordsAction[args.text].Invoke();
    }



    /**
     * Métodos associados ao Voice Recognition
     */
    private void Move()
    {
        isTurning = false;
        isWalking = true; // Set the boolean to true when the player starts walking
        playerAnimator.SetBool("IsWalking", true); // Set the IsWalking parameter in the animator to true
        targetPosition += transform.forward * speed;
    }

    private void Open()
    {
        if (currentDoor != null && keys.Count > 0)
        {
            currentDoor.ToggleDoor();
            Key key = keys[0];
            keys.Remove(key);
            keysCount.SetText("" + keys.Count);
            Debug.Log("PORTA");
        }
    }

    private void StartTurningLeft()
    {
        isTurning = true;
        targetRotation -= turnAngle; // Adjust the angle as desired
    }

    private void StartTurningRight()
    {
        isTurning = true;
        targetRotation += turnAngle; // Adjust the angle as desired

    }

    private void PlayRadio()
    {
        if (canPlay)
        {
            AudioSource audioSource = radio.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }

    private void TurnAround()
    {
        isTurning = true;
        targetRotation += 180f;
    }

    private void LightsOn()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 6f);

        // Check if any of the colliders are the objects you're interested in
        foreach (Collider collider in colliders)
        {
            if (collider.gameObject.CompareTag("BathroomLight"))
            {
                collider.gameObject.GetComponent<Light>().intensity = 1.5f;
                // Object with the specified tag is within the detection radius
                Debug.Log("Object is near!");
            }
        }
    }

    private void GetOut()
    {
        if (keys[0].GetComponent<Key>().GetNumber() == 3)
        {
            finalMessage.SetActive(true);
            Time.timeScale = 0;
        }
    }

    private void TurnTV()
    {
        if (tvActivated == true)
        {
            television.TVOn();
        }
    }

    private void DetectNearTv()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 2f);
        foreach (Collider collider in colliders)
        {
            TVCtrl tv = collider.GetComponent<TVCtrl>();
            if (tv != null)
            {
                tvActivated = true;
                television = tv;
            }
        }
    }

    /**
     * Métodos Auxiliares
     */

    // Método para detetar se colidiu e executar a animação de bater
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("floor"))
        {
            PlayCollisionAnimation();
            targetPosition -= transform.forward * 0.8f;
        }
    }
    private void PlayCollisionAnimation()
    {
        playerAnimator.SetTrigger("hit");
    }


    // Verificar qual a porta mais próxima do player
    private void DetectNearestDoor()
    {
        Door nearestDoor = null;
        float nearestDistance = float.MaxValue;

        // Get all Door objects in the scene
        Door[] doors = FindObjectsOfType<Door>();

        foreach (Door door in doors)
        {
            float distance = Vector3.Distance(transform.position, door.transform.position);
            if (distance <= interactionDistance && distance < nearestDistance)
            {
                nearestDoor = door;
                nearestDistance = distance;
            }
        }

        currentDoor = nearestDoor;
    }

    // Detetar se o Radio esta perto para poder tocar
    private void DetectPlayerNearRadio()
    {
        float distance = Vector3.Distance(transform.position, radio.transform.position);
        if (distance <= 3f)
        {
            canPlay = true;
        }
        else
        {
            canPlay = false;
        }
    }

    // Detetar se uma Key esta perto para poder apanhar
    private void PickupKey()
    {
        if (nearestKey != null)
        {
            float distance = Vector3.Distance(transform.position, nearestKey.transform.position);
            if (distance <= 2f)
            {
                keys.Add(nearestKey);
                keysCount.SetText("" + keys.Count);
                nearestKey.gameObject.SetActive(false);
                nearestKey = null;
                keyPanel.SetActive(false);
            }
        }

    }

    private void isKeyNear()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 2f);
        foreach (Collider collider in colliders)
        {
            Key key = collider.GetComponent<Key>();
            if (key != null && nearestKey == null)
            {
                nearestKey = key;
                keyPanel.SetActive(true);
                // Debug.Log("Can pick key");
            }
        }
    }


    void Update()
    {
        if (isTurning)
        {
            float currentRotation = transform.eulerAngles.y;
            float newRotation = Mathf.MoveTowardsAngle(currentRotation, targetRotation, turnSpeed * Time.deltaTime);
            transform.eulerAngles = new Vector3(0f, newRotation, 0f);

            if (Mathf.Approximately(currentRotation, targetRotation))
            {
                isTurning = false;
            }
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
            {
                isWalking = false; // Set the boolean to false when the player stops walking
                playerAnimator.SetBool("IsWalking", false); // Set the IsWalking parameter in the animator to false
            }
        }
        DetectNearestDoor();
        DetectPlayerNearRadio();
        isKeyNear();

        if (television == null)
        {
            DetectNearTv();
        }
    }
}
