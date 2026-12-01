using UnityEngine;
using UnityEngine.InputSystem; 
public class DiagnosticoJogador : MonoBehaviour
{
  [SerializeField] private Color corAlerta = Color.red;
  [SerializeField] private float forcaTeste = 7f;
  private Rigidbody2D rb;
  private SpriteRenderer sprite;
  private Color corOriginal;
  private Vector3 posicaoInicial;
  private InputAction pular;

  void Awake()
  { 
      sprite = GetComponent<SpriteRenderer>(); 
      rb = GetComponent<Rigidbody2D>();
      pular = InputSystem.actions.FindAction("Jump");
  }

  void start() 
  {
      corOriginal = sprite.color;
      posicaoInicial = transform.position;
  }

  void Update()
    {
      
      if (Keyboard.current.cKey.wasPressedThisFrame) 
      {
          sprite.color = corAlerta;
          sprite.color = (sprite.color == corAlerta) ? corOriginal : corAlerta;
          Debug.Log("Cor do jogador alterada");
      }

      if (Keyboard.current.pKey.wasPressedThisFrame) 
      {
          Debug.Log($"Posição: {transform.position}");
      }

      if (Keyboard.current.rKey.wasPressedThisFrame) 
      {
          rb.position = posicaoInicial;
          rb.linearVelocity = Vector2.zero;
          transform.position = posicaoInicial;
          Debug.Log("jogador voltou ao início");
      }

      if (pular.WasPressedThisFrame()) 
      {
          rb.AddForce(Vector2.up * forcaTeste, ForceMode2D.Impulse);
          Debug.Log("pulo detectado");
      }

      if (Keyboard.current.qKey.wasPressedThisFrame)
      {
          rb.AddForce(Vector2.left * forcaTeste, ForceMode2D.Impulse);
          Debug.Log("empurar esquerda detectado");
      }

      if (Keyboard.current.eKey.wasPressedThisFrame)
      {
          rb.AddForce(Vector2.right * forcaTeste, ForceMode2D.Impulse);
          Debug.Log("empurar direira detectado");
      }
   }
}
