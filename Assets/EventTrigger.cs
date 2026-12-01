using UnityEngine;

public class EventTrigger : MonoBehaviour
{
    public AudioClip clip;
    public string playerTag = "Player";
    public bool playOnce = true;

    [SerializeField] public ScoreManager scoreDisplay;
    private AudioSource audioSource;
    private bool hasPlayed;

    public Renderer tokenTrigger;

        void Awake()
    {
        tokenTrigger=GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
    }
    
    public void SetColor(Color color)
    {
        tokenTrigger.material.color = Color.white;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasPlayed) return;
        if (other.CompareTag("Player"))
        {
            if (hasPlayed==false)
            {
                Debug.Log("Enter Player collider");
                tokenTrigger.material.color = Color.yellow;
                audioSource.PlayOneShot(clip);
                hasPlayed = true;
                scoreDisplay.AddPoints(1);
            }
        }
    }
    void OnTriggerExit(Collider other)
    {
       if (other.CompareTag("Player"))
        {
            Debug.Log("Exit Player Trigger");
            tokenTrigger.material.color = Color.white;
            hasPlayed=false;
        }
    }
}
