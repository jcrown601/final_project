using UnityEngine;

public class Tokens : MonoBehaviour
{
    public Renderer token; 
    void Awake()
    {
        token=GetComponent<Renderer>();
    }
    
    public void SetColor(Color color)
    {
        token.material.SetColor("_Color", Color.yellow);
    }
    
}
