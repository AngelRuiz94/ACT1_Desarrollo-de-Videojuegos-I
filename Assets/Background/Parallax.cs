using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Vector3 direction;
    [SerializeField] private float heightImage;
    private Vector3 posicionInicial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //float espacio = velocidad * Time.time;
        //float resto = espacio % anchoImagen;
        float divisor = (speed * Time.time) % heightImage;

        transform.position = posicionInicial + divisor * direction;
    }
}
